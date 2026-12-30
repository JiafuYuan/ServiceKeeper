using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SqlSugar;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Guids;
using Volo.Abp.Users;
using Yi.Abp.Application.Contracts.Dtos.Keeper;
using Yi.Abp.Application.Contracts.IServices;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Consts;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Abp.Domain.Shared.Options;
using Yi.Framework.Rbac.Domain.Authorization;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.Application.Services
{
    /// <summary>
    /// ServiceKeeper Windows 托管服务管理应用服务
    /// </summary>
    [Authorize]
    [Route("api/app/managed-service")]
    public class ManagedServiceAppService : ApplicationService, IManagedServiceAppService
    {
        private static readonly string[] DefaultPreservePatterns =
        [
            "appsettings.json",
            "appsettings.*.json",
            "logs/**",
            "data/**"
        ];

        private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _repository;
        private readonly INssmExecutor _nssmExecutor;
        private readonly IGuidGenerator _guidGenerator;
        private readonly ICurrentUser _currentUser;
        private readonly ServiceKeeperOptions _options;
        private readonly IPathGuard _pathGuard;
        private readonly IServiceMonitorStore _monitorStore;
        private readonly IAlertDispatcher _alertDispatcher;

        public ManagedServiceAppService(
            ISqlSugarRepository<ManagedServiceEntity, Guid> repository,
            INssmExecutor nssmExecutor,
            IGuidGenerator guidGenerator,
            ICurrentUser currentUser,
            IOptions<ServiceKeeperOptions> options,
            IPathGuard pathGuard,
            IServiceMonitorStore monitorStore,
            IAlertDispatcher alertDispatcher)
        {
            _repository = repository;
            _nssmExecutor = nssmExecutor;
            _guidGenerator = guidGenerator;
            _currentUser = currentUser;
            _options = options.Value;
            _pathGuard = pathGuard;
            _monitorStore = monitorStore;
            _alertDispatcher = alertDispatcher;
        }

        [HttpGet]
        [Permission(ServiceKeeperPermissions.ServiceList)]
        public async Task<PagedResultDto<ManagedServiceDto>> GetListAsync([FromQuery] ManagedServiceGetListInput input)
        {
            var pageIndex = input.SkipCount <= 0 ? 1 : input.SkipCount;
            var pageSize = input.MaxResultCount <= 0 ? 20 : Math.Min(input.MaxResultCount, 200);

            RefAsync<int> total = 0;
            var keyword = input.Keyword?.Trim();
            var entities = await _repository._DbQueryable
                .Where(x => !x.IsDeleted)
                .WhereIF(!string.IsNullOrWhiteSpace(keyword),
                    x => x.ServiceName.Contains(keyword!) ||
                         x.DisplayName.Contains(keyword!) ||
                         (x.Description != null && x.Description.Contains(keyword!)) ||
                         x.WorkDirectory.Contains(keyword!) ||
                         x.ExecutablePath.Contains(keyword!))
                .WhereIF(input.Status.HasValue, x => x.LastKnownStatus == input.Status!.Value)
                .WhereIF(input.DeployMode.HasValue, x => x.DeployMode == input.DeployMode!.Value)
                .WhereIF(input.MonitorEnabled.HasValue, x => x.MonitorEnabled == input.MonitorEnabled!.Value)
                .OrderByDescending(x => x.CreationTime)
                .ToPageListAsync(pageIndex, pageSize, total);

            var items = entities.Select(MapToDto).ToList();
            return new PagedResultDto<ManagedServiceDto>(total, items);
        }

        [HttpGet("{id:guid}")]
        [Permission(ServiceKeeperPermissions.ServiceList)]
        public async Task<ManagedServiceDto> GetAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityAsync(id);
            return MapToDto(entity);
        }

        [HttpPost]
        [Permission(ServiceKeeperPermissions.ServiceAdd)]
        public async Task<ManagedServiceDto> CreateAsync([FromBody] ManagedServiceCreateUpdateInput input)
        {
            var serviceName = (input.ServiceName ?? string.Empty).Trim();
            ValidateInput(input, serviceName);

            var normalizedName = ManagedServiceEntity.NormalizeServiceName(serviceName);
            var workDir = input.WorkDirectory.Trim();
            _ = _pathGuard.ResolveAndGuardLogPath(workDir, input.StdoutLogPath, "stdout.log");
            _ = _pathGuard.ResolveAndGuardLogPath(workDir, input.StderrLogPath, "stderr.log");
            var stdoutPath = ResolveDefaultLogPath(input.StdoutLogPath, workDir, "stdout.log");
            var stderrPath = ResolveDefaultLogPath(input.StderrLogPath, workDir, "stderr.log");
            var preserveJson = NormalizePreservePatternsJson(input.PreservePatterns, input.PreservePatternsJson);

            var isWebDir = input.DeployMode == ServiceDeployModeEnum.WebDirectory;
            var entity = new ManagedServiceEntity(_guidGenerator.Create())
            {
                ServiceName = serviceName,
                DeployMode = input.DeployMode,
                DisplayName = input.DisplayName.Trim(),
                Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim(),
                WorkDirectory = workDir,
                ExecutablePath = isWebDir ? string.Empty : input.ExecutablePath.Trim(),
                Arguments = isWebDir || string.IsNullOrWhiteSpace(input.Arguments) ? null : input.Arguments.Trim(),
                StdoutLogPath = stdoutPath,
                StderrLogPath = stderrPath,
                PreservePatternsJson = preserveJson,
                StopTimeoutSeconds = input.StopTimeoutSeconds > 0 ? input.StopTimeoutSeconds : _options.DefaultStopTimeoutSeconds,
                HealthCheckSeconds = input.HealthCheckSeconds > 0 ? input.HealthCheckSeconds : _options.DefaultHealthCheckSeconds,
                AutoRollbackOnFail = input.AutoRollbackOnFail,
                MonitorEnabled = !isWebDir && input.MonitorEnabled,
                CurrentVersion = string.IsNullOrWhiteSpace(input.CurrentVersion) ? null : input.CurrentVersion.Trim(),
                LastKnownStatus = isWebDir ? ServiceStatusEnum.Unknown : ServiceStatusEnum.NotInstalled,
                CreationTime = DateTime.Now,
                CreatorId = _currentUser.Id
            };

            var db = _repository._Db;
            await ExecuteInTransactionAsync(db, async () =>
            {
                var activeExists = await db.Queryable<ManagedServiceEntity>()
                    .Where(x => !x.IsDeleted &&
                                (x.NormalizedServiceName == normalizedName ||
                                 x.ServiceName.ToUpper() == normalizedName))
                    .AnyAsync();
                if (activeExists)
                {
                    throw new UserFriendlyException($"服务名 \"{serviceName}\" 已存在（服务名不区分大小写），请使用其他服务名。");
                }

                // 在同一事务内清理大小写不敏感匹配的软删除历史墓碑，避免唯一索引冲突
                await db.Deleteable<ManagedServiceEntity>()
                    .Where(x => x.IsDeleted &&
                                (x.NormalizedServiceName == normalizedName ||
                                 x.ServiceName.ToUpper() == normalizedName))
                    .ExecuteCommandAsync();

                await _repository.InsertAsync(entity);
            });

            return MapToDto(entity);
        }

        [HttpPut("{id:guid}")]
        [Permission(ServiceKeeperPermissions.ServiceEdit)]
        public async Task<ManagedServiceDto> UpdateAsync([FromRoute] Guid id, [FromBody] ManagedServiceCreateUpdateInput input)
        {
            var entity = await GetRequiredEntityAsync(id);
            var newServiceName = (input.ServiceName ?? string.Empty).Trim();
            ValidateInput(input, newServiceName);

            var isExactNameChanged = !string.Equals(entity.ServiceName, newServiceName, StringComparison.Ordinal);
            var isDifferentServiceName = !string.Equals(entity.ServiceName, newServiceName, StringComparison.OrdinalIgnoreCase);
            var isCaseOnlyChange = isExactNameChanged && !isDifferentServiceName;

            if (isExactNameChanged && IsInstalledStatus(entity.LastKnownStatus))
            {
                throw new UserFriendlyException(
                    isCaseOnlyChange
                        ? "已安装的服务不允许修改服务名（包括大小写变更），请先卸载服务后再修改。"
                        : "已安装的服务不允许修改服务名，请先卸载服务后再修改。");
            }

            if (entity.DeployMode != input.DeployMode &&
                entity.DeployMode == ServiceDeployModeEnum.WindowsService &&
                IsInstalledStatus(entity.LastKnownStatus))
            {
                throw new UserFriendlyException("已安装的 Windows 服务不允许切换部署模式，请先卸载服务后再修改。");
            }

            var isWebDir = input.DeployMode == ServiceDeployModeEnum.WebDirectory;
            var workDir = input.WorkDirectory.Trim();
            _ = _pathGuard.ResolveAndGuardLogPath(workDir, input.StdoutLogPath, "stdout.log");
            _ = _pathGuard.ResolveAndGuardLogPath(workDir, input.StderrLogPath, "stderr.log");
            entity.DeployMode = input.DeployMode;
            entity.DisplayName = input.DisplayName.Trim();
            entity.Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim();
            entity.WorkDirectory = workDir;
            entity.ExecutablePath = isWebDir ? string.Empty : input.ExecutablePath.Trim();
            entity.Arguments = isWebDir || string.IsNullOrWhiteSpace(input.Arguments) ? null : input.Arguments.Trim();
            entity.StdoutLogPath = ResolveDefaultLogPath(input.StdoutLogPath, workDir, "stdout.log");
            entity.StderrLogPath = ResolveDefaultLogPath(input.StderrLogPath, workDir, "stderr.log");
            entity.PreservePatternsJson = NormalizePreservePatternsJson(input.PreservePatterns, input.PreservePatternsJson);
            entity.StopTimeoutSeconds = input.StopTimeoutSeconds > 0 ? input.StopTimeoutSeconds : _options.DefaultStopTimeoutSeconds;
            entity.HealthCheckSeconds = input.HealthCheckSeconds > 0 ? input.HealthCheckSeconds : _options.DefaultHealthCheckSeconds;
            entity.AutoRollbackOnFail = input.AutoRollbackOnFail;
            entity.MonitorEnabled = !isWebDir && input.MonitorEnabled;
            entity.CurrentVersion = string.IsNullOrWhiteSpace(input.CurrentVersion) ? null : input.CurrentVersion.Trim();
            if (isWebDir)
            {
                entity.LastKnownStatus = ServiceStatusEnum.Unknown;
                entity.LastPid = null;
            }
            entity.LastModificationTime = DateTime.Now;
            entity.LastModifierId = _currentUser.Id;

            var db = _repository._Db;
            await ExecuteInTransactionAsync(db, async () =>
            {
                if (isExactNameChanged)
                {
                    var normalizedNewName = ManagedServiceEntity.NormalizeServiceName(newServiceName);
                    var duplicate = await db.Queryable<ManagedServiceEntity>()
                        .Where(x => !x.IsDeleted &&
                                    x.Id != id &&
                                    (x.NormalizedServiceName == normalizedNewName ||
                                     x.ServiceName.ToUpper() == normalizedNewName))
                        .AnyAsync();
                    if (duplicate)
                    {
                        throw new UserFriendlyException($"服务名 \"{newServiceName}\" 已被其他记录占用（服务名不区分大小写）。");
                    }

                    await db.Deleteable<ManagedServiceEntity>()
                        .Where(x => x.IsDeleted &&
                                    x.Id != id &&
                                    (x.NormalizedServiceName == normalizedNewName ||
                                     x.ServiceName.ToUpper() == normalizedNewName))
                        .ExecuteCommandAsync();

                    entity.ServiceName = newServiceName;
                }
                else
                {
                    entity.NormalizedServiceName = ManagedServiceEntity.NormalizeServiceName(entity.ServiceName);
                }

                await _repository.UpdateAsync(entity);
            });

            return MapToDto(entity);
        }

        [HttpDelete("{id:guid}")]
        [Permission(ServiceKeeperPermissions.ServiceRemove)]
        public async Task DeleteAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityAsync(id);
            if (IsInstalledStatus(entity.LastKnownStatus))
            {
                throw new UserFriendlyException("服务仍处于已安装状态，请先停止并卸载后再删除托管记录，避免产生孤儿服务。");
            }

            entity.IsDeleted = true;
            entity.LastModificationTime = DateTime.Now;
            entity.LastModifierId = _currentUser.Id;
            await _repository.UpdateAsync(entity);
            _monitorStore.RemoveSnapshot(id);
        }

        [HttpGet("nssm-info")]
        [Permission(ServiceKeeperPermissions.ServiceList)]
        public async Task<NssmInfoDto> GetNssmInfoAsync()
        {
            var detect = await _nssmExecutor.DetectNssmAsync();
            return new NssmInfoDto
            {
                IsAvailable = detect.IsAvailable,
                ResolvedPath = detect.ResolvedPath,
                Version = detect.Version,
                Source = detect.Source,
                Message = detect.Message
            };
        }

        [HttpPost("{id:guid}/install")]
        [Permission(ServiceKeeperPermissions.ServiceControl)]
        public async Task<ServiceControlResultDto> InstallAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityAsync(id);
            EnsureWindowsServiceMode(entity);
            var cmdResult = await _nssmExecutor.InstallAsync(entity);
            return await FinalizeControlActionAsync(entity, "Install", cmdResult, updateStartTime: false);
        }

        [HttpPost("{id:guid}/start")]
        [Permission(ServiceKeeperPermissions.ServiceControl)]
        public async Task<ServiceControlResultDto> StartAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityAsync(id);
            EnsureWindowsServiceMode(entity);
            var cmdResult = await _nssmExecutor.StartAsync(entity.ServiceName);
            return await FinalizeControlActionAsync(entity, "Start", cmdResult, updateStartTime: cmdResult.IsSuccess);
        }

        [HttpPost("{id:guid}/stop")]
        [Permission(ServiceKeeperPermissions.ServiceControl)]
        public async Task<ServiceControlResultDto> StopAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityAsync(id);
            EnsureWindowsServiceMode(entity);
            _monitorStore.MarkExpectedTransition(entity.Id, ResolveExpectedMaintenanceWindow(entity));
            var cmdResult = await _nssmExecutor.StopAsync(entity.ServiceName);
            return await FinalizeControlActionAsync(entity, "Stop", cmdResult, updateStartTime: false);
        }

        [HttpPost("{id:guid}/restart")]
        [Permission(ServiceKeeperPermissions.ServiceControl)]
        public async Task<ServiceControlResultDto> RestartAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityAsync(id);
            EnsureWindowsServiceMode(entity);
            _monitorStore.MarkExpectedTransition(entity.Id, ResolveExpectedMaintenanceWindow(entity));

            try
            {
                var cmdResult = await _nssmExecutor.RestartAsync(entity.ServiceName);
                var result = await FinalizeControlActionAsync(entity, "Restart", cmdResult, updateStartTime: cmdResult.IsSuccess);
                if (!result.IsSuccess)
                {
                    await PublishRestartFailedAlertSafeAsync(entity, result.Message);
                }

                return result;
            }
            catch (Exception ex)
            {
                await PublishRestartFailedAlertSafeAsync(entity, $"重启服务发生异常：{ex.Message}");
                throw;
            }
        }

        [HttpPost("{id:guid}/uninstall")]
        [Permission(ServiceKeeperPermissions.ServiceControl)]
        public async Task<ServiceControlResultDto> UninstallAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityAsync(id);
            EnsureWindowsServiceMode(entity);
            _monitorStore.MarkExpectedTransition(entity.Id, ResolveExpectedMaintenanceWindow(entity));
            var cmdResult = await _nssmExecutor.RemoveAsync(entity.ServiceName);
            return await FinalizeControlActionAsync(entity, "Uninstall", cmdResult, updateStartTime: false);
        }

        [HttpPost("{id:guid}/refresh-status")]
        [Permission(ServiceKeeperPermissions.ServiceList)]
        public async Task<ManagedServiceDto> RefreshStatusAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityAsync(id);
            if (entity.DeployMode == ServiceDeployModeEnum.WebDirectory)
            {
                return MapToDto(entity);
            }

            var statusResult = await _nssmExecutor.GetStatusAsync(entity.ServiceName);
            entity.LastKnownStatus = statusResult.Status;
            entity.LastCheckTime = DateTime.Now;
            await _repository.UpdateAsync(entity);
            return MapToDto(entity);
        }

        private static void EnsureWindowsServiceMode(ManagedServiceEntity entity)
        {
            if (entity.DeployMode == ServiceDeployModeEnum.WebDirectory)
            {
                throw new UserFriendlyException("当前项为「Web 目录发布」模式，无需执行 Windows 服务安装或启停操作，请直接使用「安全升级」发布目录文件。");
            }
        }

        [HttpPut("{id:guid}/preserve-patterns")]
        [Permission(ServiceKeeperPermissions.ServiceEdit)]
        public async Task<ManagedServiceDto> UpdatePreservePatternsAsync(
            [FromRoute] Guid id,
            [FromBody] UpdatePreservePatternsInput input)
        {
            if (input == null)
            {
                throw new UserFriendlyException("请求参数不能为空。");
            }

            var entity = await GetRequiredEntityAsync(id);
            entity.PreservePatternsJson = NormalizePreservePatternsJson(input.PreservePatterns ?? new List<string>(), null);
            entity.LastModificationTime = DateTime.Now;
            entity.LastModifierId = _currentUser.Id;
            await _repository.UpdateAsync(entity);
            return MapToDto(entity);
        }

        private static TimeSpan ResolveExpectedMaintenanceWindow(ManagedServiceEntity entity)
        {
            return TimeSpan.FromSeconds(Math.Max(60, entity.StopTimeoutSeconds + 30));
        }

        private async Task PublishRestartFailedAlertSafeAsync(ManagedServiceEntity entity, string reason)
        {
            try
            {
                await _alertDispatcher.PublishEventAsync(new AlertEventPayload
                {
                    ServiceId = entity.Id,
                    ServiceName = entity.ServiceName,
                    DisplayName = entity.DisplayName,
                    EventType = AlertEventTypeEnum.RestartFailed,
                    Reason = reason,
                    OccurredAt = DateTime.Now,
                    WorkDirectory = entity.WorkDirectory,
                    StdoutLogPath = entity.StdoutLogPath,
                    StderrLogPath = entity.StderrLogPath
                });
            }
            catch
            {
                // 告警发布失败绝不掩盖原始业务结果或异常
            }
        }

        private async Task<ManagedServiceEntity> GetRequiredEntityAsync(Guid id)
        {
            var entity = await _repository.GetFirstAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null)
            {
                throw new UserFriendlyException("未找到指定的托管服务记录。");
            }

            return entity;
        }

        private async Task<ServiceControlResultDto> FinalizeControlActionAsync(
            ManagedServiceEntity entity,
            string action,
            NssmCommandResult cmdResult,
            bool updateStartTime)
        {
            var statusResult = await _nssmExecutor.GetStatusAsync(entity.ServiceName);
            entity.LastKnownStatus = statusResult.Status;
            entity.LastCheckTime = DateTime.Now;
            if (updateStartTime)
            {
                entity.LastStartTime = DateTime.Now;
            }

            await _repository.UpdateAsync(entity);

            var msg = cmdResult.IsSuccess
                ? $"{action} 执行成功，当前状态：{statusResult.Status}"
                : (!string.IsNullOrWhiteSpace(cmdResult.ErrorMessage)
                    ? cmdResult.ErrorMessage
                    : $"{action} 执行失败（ExitCode={cmdResult.ExitCode}）");

            return new ServiceControlResultDto
            {
                ServiceId = entity.Id,
                ServiceName = entity.ServiceName,
                Action = action,
                IsSuccess = cmdResult.IsSuccess,
                ExitCode = cmdResult.ExitCode,
                CurrentStatus = statusResult.Status,
                Message = msg,
                StandardOutput = cmdResult.StandardOutput,
                StandardError = cmdResult.StandardError
            };
        }

        /// <summary>
        /// 明确定义 Windows SCM 已安装状态集合（不含 Unknown / NotInstalled / Error）
        /// </summary>
        internal static bool IsInstalledStatus(ServiceStatusEnum status)
            => status is ServiceStatusEnum.Stopped
                or ServiceStatusEnum.Starting
                or ServiceStatusEnum.Running
                or ServiceStatusEnum.Stopping
                or ServiceStatusEnum.Paused;

        private static async Task ExecuteInTransactionAsync(ISqlSugarClient db, Func<Task> action)
        {
            var ownsTransaction = db.Ado.Transaction == null;
            if (ownsTransaction)
            {
                await db.Ado.BeginTranAsync();
            }

            try
            {
                await action();
                if (ownsTransaction)
                {
                    await db.Ado.CommitTranAsync();
                }
            }
            catch
            {
                if (ownsTransaction)
                {
                    try
                    {
                        await db.Ado.RollbackTranAsync();
                    }
                    catch
                    {
                        // 忽略回滚二次异常，保留原始异常
                    }
                }

                throw;
            }
        }

        internal static void ValidateInput(ManagedServiceCreateUpdateInput input, string serviceName)
        {
            NssmExecutor.ValidateServiceName(serviceName);
            NssmExecutor.ValidateNoControlChars(input.DisplayName, "展示名称");
            NssmExecutor.ValidateNoControlChars(input.Description, "服务描述");
            NssmExecutor.ValidateNoControlChars(input.Arguments, "启动参数");
            NssmExecutor.ValidateNoControlChars(input.CurrentVersion, "当前版本");

            if (string.IsNullOrWhiteSpace(input.DisplayName))
            {
                throw new UserFriendlyException("展示名称不能为空。");
            }

            var fullWorkDir = NssmExecutor.ValidateWorkDirectory(input.WorkDirectory);
            var isWebDir = input.DeployMode == ServiceDeployModeEnum.WebDirectory;
            NssmExecutor.ValidatePathField(input.ExecutablePath, "主程序路径", required: !isWebDir, fullWorkDir);
            NssmExecutor.ValidatePathField(input.StdoutLogPath, "标准输出日志路径", required: false, fullWorkDir);
            NssmExecutor.ValidatePathField(input.StderrLogPath, "标准错误日志路径", required: false, fullWorkDir);
        }

        internal static string ResolveDefaultLogPath(string? configuredPath, string workDirectory, string defaultFileName)
        {
            if (!string.IsNullOrWhiteSpace(configuredPath))
            {
                return configuredPath.Trim();
            }

            return Path.GetFullPath(Path.Combine(workDirectory.Trim(), "logs", defaultFileName));
        }

        private static string NormalizePreservePatternsJson(List<string>? patterns, string? patternsJson)
        {
            List<string>? parsed = null;
            if (patterns != null)
            {
                parsed = patterns
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Select(p => p.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            else if (!string.IsNullOrWhiteSpace(patternsJson))
            {
                try
                {
                    parsed = JsonSerializer.Deserialize<List<string>>(patternsJson)?
                        .Where(p => !string.IsNullOrWhiteSpace(p))
                        .Select(p => p.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
                }
                catch
                {
                    throw new UserFriendlyException("保留白名单 PreservePatternsJson 必须为合法的 JSON 字符串数组。");
                }
            }

            if (parsed == null)
            {
                parsed = DefaultPreservePatterns.ToList();
            }

            return JsonSerializer.Serialize(parsed);
        }

        private static List<string> DeserializePreservePatterns(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return DefaultPreservePatterns.ToList();
            }

            try
            {
                return JsonSerializer.Deserialize<List<string>>(json) ?? DefaultPreservePatterns.ToList();
            }
            catch
            {
                return DefaultPreservePatterns.ToList();
            }
        }

        private static ManagedServiceDto MapToDto(ManagedServiceEntity entity)
        {
            return new ManagedServiceDto
            {
                Id = entity.Id,
                ServiceName = entity.ServiceName,
                DeployMode = entity.DeployMode,
                DisplayName = entity.DisplayName,
                Description = entity.Description,
                WorkDirectory = entity.WorkDirectory,
                ExecutablePath = entity.ExecutablePath,
                Arguments = entity.Arguments,
                StdoutLogPath = entity.StdoutLogPath,
                StderrLogPath = entity.StderrLogPath,
                PreservePatternsJson = entity.PreservePatternsJson,
                PreservePatterns = DeserializePreservePatterns(entity.PreservePatternsJson),
                StopTimeoutSeconds = entity.StopTimeoutSeconds,
                HealthCheckSeconds = entity.HealthCheckSeconds,
                AutoRollbackOnFail = entity.AutoRollbackOnFail,
                MonitorEnabled = entity.MonitorEnabled,
                CurrentVersion = entity.CurrentVersion,
                LastKnownStatus = entity.LastKnownStatus,
                LastPid = entity.LastPid,
                LastCheckTime = entity.LastCheckTime,
                LastStartTime = entity.LastStartTime,
                CreationTime = entity.CreationTime,
                LastModificationTime = entity.LastModificationTime
            };
        }
    }
}
