using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SqlSugar;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Guids;
using Volo.Abp.Uow;
using Volo.Abp.Users;
using Yi.Abp.Application.Contracts.Dtos.Keeper;
using Yi.Abp.Application.Contracts.IServices;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Consts;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Abp.Domain.Shared.Models;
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
        private const int UploadStreamBufferSize = 81920;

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
        private readonly IStartupProgramDetector _startupProgramDetector;
        private readonly IPackageValidator _packageValidator;
        private readonly IUnitOfWorkManager? _unitOfWorkManager;
        private readonly Func<DateTime> _utcClock;

        [ActivatorUtilitiesConstructor]
        public ManagedServiceAppService(
            ISqlSugarRepository<ManagedServiceEntity, Guid> repository,
            INssmExecutor nssmExecutor,
            IGuidGenerator guidGenerator,
            ICurrentUser currentUser,
            IOptions<ServiceKeeperOptions> options,
            IPathGuard pathGuard,
            IServiceMonitorStore monitorStore,
            IAlertDispatcher alertDispatcher,
            IStartupProgramDetector startupProgramDetector,
            IPackageValidator packageValidator,
            IUnitOfWorkManager unitOfWorkManager)
            : this(
                repository,
                nssmExecutor,
                guidGenerator,
                currentUser,
                options,
                pathGuard,
                monitorStore,
                alertDispatcher,
                startupProgramDetector,
                packageValidator,
                unitOfWorkManager,
                utcClock: null)
        {
        }

        internal ManagedServiceAppService(
            ISqlSugarRepository<ManagedServiceEntity, Guid> repository,
            INssmExecutor nssmExecutor,
            IGuidGenerator guidGenerator,
            ICurrentUser currentUser,
            IOptions<ServiceKeeperOptions> options,
            IPathGuard pathGuard,
            IServiceMonitorStore monitorStore,
            IAlertDispatcher alertDispatcher,
            IStartupProgramDetector? startupProgramDetector = null,
            IPackageValidator? packageValidator = null,
            IUnitOfWorkManager? unitOfWorkManager = null,
            Func<DateTime>? utcClock = null)
        {
            _repository = repository;
            _nssmExecutor = nssmExecutor;
            _guidGenerator = guidGenerator;
            _currentUser = currentUser;
            _options = options.Value;
            _pathGuard = pathGuard;
            _monitorStore = monitorStore;
            _alertDispatcher = alertDispatcher;
            _startupProgramDetector = startupProgramDetector ?? new StartupProgramDetector();
            _packageValidator = packageValidator ?? new ZipPackageValidator(pathGuard, options);
            _unitOfWorkManager = unitOfWorkManager;
            _utcClock = utcClock ?? (() => DateTime.UtcNow);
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
            var validated = ValidateInput(input, serviceName);

            var normalizedName = ManagedServiceEntity.NormalizeServiceName(serviceName);
            var workDir = input.WorkDirectory.Trim();
            _ = _pathGuard.ResolveAndGuardLogPath(workDir, input.StdoutLogPath, "stdout.log");
            _ = _pathGuard.ResolveAndGuardLogPath(workDir, input.StderrLogPath, "stderr.log");
            var stdoutPath = ResolveDefaultLogPath(input.StdoutLogPath, workDir, "stdout.log");
            var stderrPath = ResolveDefaultLogPath(input.StderrLogPath, workDir, "stderr.log");
            var preserveJson = NormalizePreservePatternsJson(input.PreservePatterns, input.PreservePatternsJson);

            var isWebDir = input.DeployMode == ServiceDeployModeEnum.WebDirectory;
            var allowMonitor = !isWebDir || validated.HealthCheck.HealthCheckType != HealthCheckTypeEnum.None;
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
                MonitorEnabled = allowMonitor && input.MonitorEnabled,
                HealthCheckType = validated.HealthCheck.HealthCheckType,
                HealthCheckUrl = validated.HealthCheck.HealthCheckUrl,
                HealthCheckTcpHost = validated.HealthCheck.HealthCheckTcpHost,
                HealthCheckTcpPort = validated.HealthCheck.HealthCheckTcpPort,
                HealthCheckTimeoutSeconds = validated.HealthCheck.HealthCheckTimeoutSeconds,
                HealthCheckExpectedStatusCode = validated.HealthCheck.HealthCheckExpectedStatusCode,
                MaxBackupsToKeep = validated.MaxBackupsToKeep,
                EnvironmentVariablesJson = isWebDir ? null : validated.EnvironmentVariablesJson,
                StartMode = isWebDir ? ServiceStartModeEnum.Auto : input.StartMode,
                RestartDelayMs = isWebDir ? 5000 : input.RestartDelayMs,
                ThrottleSeconds = isWebDir ? 15 : input.ThrottleSeconds,
                ExitAction = isWebDir ? NssmExecutor.DefaultExitAction : validated.ExitAction,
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
            var validated = ValidateInput(input, newServiceName);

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
            var allowMonitor = !isWebDir || validated.HealthCheck.HealthCheckType != HealthCheckTypeEnum.None;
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
            entity.MonitorEnabled = allowMonitor && input.MonitorEnabled;
            entity.HealthCheckType = validated.HealthCheck.HealthCheckType;
            entity.HealthCheckUrl = validated.HealthCheck.HealthCheckUrl;
            entity.HealthCheckTcpHost = validated.HealthCheck.HealthCheckTcpHost;
            entity.HealthCheckTcpPort = validated.HealthCheck.HealthCheckTcpPort;
            entity.HealthCheckTimeoutSeconds = validated.HealthCheck.HealthCheckTimeoutSeconds;
            entity.HealthCheckExpectedStatusCode = validated.HealthCheck.HealthCheckExpectedStatusCode;
            entity.MaxBackupsToKeep = validated.MaxBackupsToKeep;
            entity.EnvironmentVariablesJson = isWebDir ? null : validated.EnvironmentVariablesJson;
            entity.StartMode = isWebDir ? ServiceStartModeEnum.Auto : input.StartMode;
            entity.RestartDelayMs = isWebDir ? 5000 : input.RestartDelayMs;
            entity.ThrottleSeconds = isWebDir ? 15 : input.ThrottleSeconds;
            entity.ExitAction = isWebDir ? NssmExecutor.DefaultExitAction : validated.ExitAction;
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
        [UnitOfWork(IsDisabled = true)]
        public async Task<ServiceControlResultDto> InstallAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityInShortUowAsync(id);
            EnsureWindowsServiceMode(entity);
            var cmdResult = await _nssmExecutor.InstallAsync(entity);
            return await FinalizeControlActionAsync(entity, "Install", cmdResult, updateStartTime: false);
        }

        [HttpPost("{id:guid}/start")]
        [Permission(ServiceKeeperPermissions.ServiceControl)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<ServiceControlResultDto> StartAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityInShortUowAsync(id);
            EnsureWindowsServiceMode(entity);
            var cmdResult = await _nssmExecutor.StartAsync(entity.ServiceName);
            return await FinalizeControlActionAsync(entity, "Start", cmdResult, updateStartTime: cmdResult.IsSuccess);
        }

        [HttpPost("{id:guid}/stop")]
        [Permission(ServiceKeeperPermissions.ServiceControl)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<ServiceControlResultDto> StopAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityInShortUowAsync(id);
            EnsureWindowsServiceMode(entity);
            _monitorStore.MarkExpectedTransition(entity.Id, ResolveExpectedMaintenanceWindow(entity));
            var cmdResult = await _nssmExecutor.StopAsync(entity.ServiceName);
            return await FinalizeControlActionAsync(entity, "Stop", cmdResult, updateStartTime: false);
        }

        [HttpPost("{id:guid}/restart")]
        [Permission(ServiceKeeperPermissions.ServiceControl)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<ServiceControlResultDto> RestartAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityInShortUowAsync(id);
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
        [UnitOfWork(IsDisabled = true)]
        public async Task<ServiceControlResultDto> UninstallAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityInShortUowAsync(id);
            EnsureWindowsServiceMode(entity);
            _monitorStore.MarkExpectedTransition(entity.Id, ResolveExpectedMaintenanceWindow(entity));
            var cmdResult = await _nssmExecutor.RemoveAsync(entity.ServiceName);
            return await FinalizeControlActionAsync(entity, "Uninstall", cmdResult, updateStartTime: false);
        }

        [HttpPost("{id:guid}/sync-nssm-config")]
        [Permission(ServiceKeeperPermissions.ServiceControl)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<ServiceControlResultDto> SyncNssmConfigAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityInShortUowAsync(id);
            EnsureWindowsServiceMode(entity);
            if (!IsInstalledStatus(entity.LastKnownStatus))
            {
                throw new UserFriendlyException("仅已安装的 Windows 服务允许同步 NSSM 配置，请先安装服务或刷新服务状态。");
            }

            var cmdResult = await _nssmExecutor.ApplyRuntimeConfigAsync(entity);
            var result = await FinalizeControlActionAsync(entity, "SyncNssmConfig", cmdResult, updateStartTime: false);
            if (result.IsSuccess)
            {
                result.Message = $"NSSM 运行配置已同步至「{entity.ServiceName}」，请重启服务以使最新参数生效。";
            }

            return result;
        }

        [HttpPost("{id:guid}/refresh-status")]
        [Permission(ServiceKeeperPermissions.ServiceList)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<ManagedServiceDto> RefreshStatusAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredEntityInShortUowAsync(id);
            if (entity.DeployMode == ServiceDeployModeEnum.WebDirectory)
            {
                return MapToDto(entity);
            }

            var statusResult = await _nssmExecutor.GetStatusAsync(entity.ServiceName);
            var checkTime = DateTime.Now;
            var isActiveState = statusResult.Status is ServiceStatusEnum.Running
                or ServiceStatusEnum.Starting
                or ServiceStatusEnum.Stopping
                or ServiceStatusEnum.Paused;
            var effectivePid = isActiveState ? entity.LastPid : null;

            await UpdateServiceControlStatusInShortUowAsync(
                entity,
                statusResult.Status,
                effectivePid,
                checkTime,
                startTime: null);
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

        [HttpGet("detect-startup")]
        [Permission(ServiceKeeperPermissions.ServiceList)]
        public Task<StartupProgramDetectionDto> DetectStartupAsync([FromQuery] string workDirectory)
        {
            var result = _startupProgramDetector.DetectInDirectory(workDirectory);
            return Task.FromResult(new StartupProgramDetectionDto
            {
                WorkDirectory = result.WorkDirectory,
                DirectoryExists = result.DirectoryExists,
                IsTruncated = result.IsTruncated,
                ScannedFileCount = result.ScannedFileCount,
                Candidates = result.Candidates.Select(MapCandidateToDto).ToList()
            });
        }

        [HttpPost("upload-bootstrap-package")]
        [Permission(ServiceKeeperPermissions.ServiceAdd)]
        public async Task<BootstrapUploadedPackageDto> UploadBootstrapPackageAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
            {
                throw new UserFriendlyException("请上传非空的 .zip 程序压缩包文件。");
            }

            var rawFileName = Path.GetFileName(file.FileName ?? string.Empty);
            if (string.IsNullOrWhiteSpace(rawFileName) ||
                !rawFileName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                throw new UserFriendlyException("仅支持上传 .zip 格式的程序压缩包文件。");
            }

            var maxPackageBytes = _options.GetMaxPackageSizeBytes();
            if (file.Length > maxPackageBytes)
            {
                throw new UserFriendlyException(
                    $"压缩包大小超过配置上限（{_options.MaxPackageSizeMb} MB）。");
            }

            var packagesRoot = Path.TrimEndingDirectorySeparator(_options.ResolvePackagesRootDir());
            CleanupExpiredBootstrapPackagesBestEffort(packagesRoot);

            var bootstrapDir = Path.GetFullPath(Path.Combine(packagesRoot, "bootstrap"));
            if (!_pathGuard.IsPathWithinRoot(bootstrapDir, packagesRoot, allowEqual: false) ||
                FileSystemCleanupHelper.IsReparsePoint(bootstrapDir))
            {
                throw new UserFriendlyException("安全拦截：bootstrap 上传目录越出 packages 根目录边界或为符号链接。");
            }

            Directory.CreateDirectory(bootstrapDir);

            var packageToken = Guid.NewGuid().ToString("N");
            var safeFileName = ServiceUpgradeAppService.SanitizeZipFileName(rawFileName);
            var savedFilePath = Path.GetFullPath(Path.Combine(bootstrapDir, $"{packageToken}_{safeFileName}"));

            if (!_pathGuard.IsPathWithinRoot(savedFilePath, bootstrapDir, allowEqual: false))
            {
                throw new UserFriendlyException("安全拦截：上传文件路径越出受控目录边界。");
            }

            try
            {
                long totalWritten = 0;
                var buffer = new byte[UploadStreamBufferSize];
                await using (var inputStream = file.OpenReadStream())
                await using (var outputStream = new FileStream(
                    savedFilePath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    UploadStreamBufferSize,
                    useAsync: true))
                {
                    int bytesRead;
                    while ((bytesRead = await inputStream.ReadAsync(buffer.AsMemory(0, buffer.Length))) > 0)
                    {
                        totalWritten += bytesRead;
                        if (totalWritten > maxPackageBytes)
                        {
                            throw new UserFriendlyException(
                                $"压缩包大小超过配置上限（{_options.MaxPackageSizeMb} MB），已中止接收并清理残片。");
                        }

                        await outputStream.WriteAsync(buffer.AsMemory(0, bytesRead));
                    }
                }

                var validation = await _packageValidator.ValidateAsync(savedFilePath, stripTopLevelDirectory: false);
                var candidates = _startupProgramDetector.DetectInEntries(validation.FileRelativePaths);
                var candidatesWhenStripped = validation.SuggestedStripTopLevel
                    ? _startupProgramDetector.DetectInEntries(StripTopLevelFromPaths(validation.FileRelativePaths))
                    : candidates;

                return new BootstrapUploadedPackageDto
                {
                    PackageToken = packageToken,
                    FileName = safeFileName,
                    SizeBytes = validation.SizeBytes,
                    Sha256 = validation.Sha256,
                    EntryCount = validation.EntryCount,
                    TopLevelEntries = validation.TopLevelEntries,
                    SuggestedStripTopLevel = validation.SuggestedStripTopLevel,
                    Candidates = candidates.Select(MapCandidateToDto).ToList(),
                    CandidatesWhenStripped = candidatesWhenStripped.Select(MapCandidateToDto).ToList()
                };
            }
            catch
            {
                FileSystemCleanupHelper.SafeDeleteFile(savedFilePath);
                throw;
            }
        }

        [HttpPost("create-from-package")]
        [Permission(ServiceKeeperPermissions.ServiceAdd)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<ManagedServiceDto> CreateFromPackageAsync([FromBody] CreateServiceFromPackageInput input)
        {
            if (input == null)
            {
                throw new UserFriendlyException("请求参数不能为空。");
            }

            var serviceName = (input.ServiceName ?? string.Empty).Trim();
            var validated = ValidateInput(input, serviceName);

            var rawWorkDir = (input.WorkDirectory ?? string.Empty).Trim();
            ValidateBootstrapWorkDirectorySafety(rawWorkDir);
            var fullWorkDir = Path.TrimEndingDirectorySeparator(NssmExecutor.ValidateWorkDirectory(rawWorkDir));

            // 校验日志路径（即使新建目录尚未存在，仍严格拦截越出工作目录与白名单的外部路径）
            _ = _pathGuard.ResolveAndGuardLogPath(fullWorkDir, input.StdoutLogPath, "stdout.log");
            _ = _pathGuard.ResolveAndGuardLogPath(fullWorkDir, input.StderrLogPath, "stderr.log");

            var packagesRoot = Path.TrimEndingDirectorySeparator(_options.ResolvePackagesRootDir());
            CleanupExpiredBootstrapPackagesBestEffort(packagesRoot);
            var bootstrapZipPath = ResolveControlledBootstrapPackagePath(packagesRoot, input.PackageToken);

            // 校验目标工作目录及现有祖先均非 ReparsePoint/Junction，且目标不能是已存在文件或非空目录
            EnsureNoReparsePointOnTargetOrAncestors(fullWorkDir);

            if (File.Exists(fullWorkDir))
            {
                throw new UserFriendlyException($"目标工作目录路径已存在同名文件：{fullWorkDir}");
            }

            var workDirExistedBefore = Directory.Exists(fullWorkDir);
            if (workDirExistedBefore)
            {
                if (Directory.EnumerateFileSystemEntries(fullWorkDir).Any())
                {
                    throw new UserFriendlyException(
                        "目标工作目录已存在且非空，为防止误覆盖宿主机已有程序，请选择空目录或新建目录路径。");
                }
            }

            var normalizedName = ManagedServiceEntity.NormalizeServiceName(serviceName);

            // 1. 短 UoW 预检服务名是否重复（避免无效解压和磁盘写入）
            var activeDuplicate = await CheckActiveServiceNameExistsInShortUowAsync(normalizedName);
            if (activeDuplicate)
            {
                throw new UserFriendlyException($"服务名 \"{serviceName}\" 已存在（服务名不区分大小写），请使用其他服务名。");
            }

            var stagingDir = Path.GetFullPath(Path.Combine(packagesRoot, "staging", $"bootstrap-{Guid.NewGuid():N}"));
            if (!_pathGuard.IsPathWithinRoot(stagingDir, packagesRoot, allowEqual: false))
            {
                throw new UserFriendlyException("安全拦截：解压暂存目录越出 packages 根目录边界。");
            }

            var firstNonExistentAncestor = workDirExistedBefore ? null : FindFirstNonExistentAncestor(fullWorkDir);
            var touchedWorkDir = false;

            try
            {
                // 2. 解压至 staging 暂存目录
                var extractResult = await _packageValidator.ValidateAndExtractAsync(
                    bootstrapZipPath,
                    stagingDir,
                    input.StripTopLevelDirectory);

                // 3. 部署至目标工作目录（部署前再次核验目标目录非 ReparsePoint 且为空）
                EnsureNoReparsePointOnTargetOrAncestors(fullWorkDir);
                if (Directory.Exists(fullWorkDir) && Directory.EnumerateFileSystemEntries(fullWorkDir).Any())
                {
                    throw new UserFriendlyException("目标工作目录在部署前变为非空，已中止操作以防覆盖已有文件。");
                }

                Directory.CreateDirectory(fullWorkDir);
                touchedWorkDir = true;

                foreach (var relPath in extractResult.ExtractedFileRelativePaths)
                {
                    var sourcePath = Path.GetFullPath(Path.Combine(stagingDir, relPath.Replace('/', Path.DirectorySeparatorChar)));
                    var destResolved = _pathGuard.ResolveFilePath(fullWorkDir, relPath);
                    var destParent = Path.GetDirectoryName(destResolved.FullPath);
                    if (!string.IsNullOrWhiteSpace(destParent))
                    {
                        Directory.CreateDirectory(destParent);
                    }

                    File.Copy(sourcePath, destResolved.FullPath, overwrite: true);
                }

                // 4. 短事务 UoW 复核不重复、清理同名软删墓碑并写入 Sk_ManagedService（绝不调用 nssm install）
                var stdoutPath = ResolveDefaultLogPath(input.StdoutLogPath, fullWorkDir, "stdout.log");
                var stderrPath = ResolveDefaultLogPath(input.StderrLogPath, fullWorkDir, "stderr.log");
                var preserveJson = NormalizePreservePatternsJson(input.PreservePatterns, input.PreservePatternsJson);
                var isWebDir = input.DeployMode == ServiceDeployModeEnum.WebDirectory;
                var allowMonitor = !isWebDir || validated.HealthCheck.HealthCheckType != HealthCheckTypeEnum.None;

                var entity = new ManagedServiceEntity(_guidGenerator.Create())
                {
                    ServiceName = serviceName,
                    DeployMode = input.DeployMode,
                    DisplayName = input.DisplayName.Trim(),
                    Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim(),
                    WorkDirectory = fullWorkDir,
                    ExecutablePath = isWebDir ? string.Empty : input.ExecutablePath.Trim(),
                    Arguments = isWebDir || string.IsNullOrWhiteSpace(input.Arguments) ? null : input.Arguments.Trim(),
                    StdoutLogPath = stdoutPath,
                    StderrLogPath = stderrPath,
                    PreservePatternsJson = preserveJson,
                    StopTimeoutSeconds = input.StopTimeoutSeconds > 0 ? input.StopTimeoutSeconds : _options.DefaultStopTimeoutSeconds,
                    HealthCheckSeconds = input.HealthCheckSeconds > 0 ? input.HealthCheckSeconds : _options.DefaultHealthCheckSeconds,
                    AutoRollbackOnFail = input.AutoRollbackOnFail,
                    MonitorEnabled = allowMonitor && input.MonitorEnabled,
                    HealthCheckType = validated.HealthCheck.HealthCheckType,
                    HealthCheckUrl = validated.HealthCheck.HealthCheckUrl,
                    HealthCheckTcpHost = validated.HealthCheck.HealthCheckTcpHost,
                    HealthCheckTcpPort = validated.HealthCheck.HealthCheckTcpPort,
                    HealthCheckTimeoutSeconds = validated.HealthCheck.HealthCheckTimeoutSeconds,
                    HealthCheckExpectedStatusCode = validated.HealthCheck.HealthCheckExpectedStatusCode,
                    MaxBackupsToKeep = validated.MaxBackupsToKeep,
                    EnvironmentVariablesJson = isWebDir ? null : validated.EnvironmentVariablesJson,
                    StartMode = isWebDir ? ServiceStartModeEnum.Auto : input.StartMode,
                    RestartDelayMs = isWebDir ? 5000 : input.RestartDelayMs,
                    ThrottleSeconds = isWebDir ? 15 : input.ThrottleSeconds,
                    ExitAction = isWebDir ? NssmExecutor.DefaultExitAction : validated.ExitAction,
                    CurrentVersion = string.IsNullOrWhiteSpace(input.CurrentVersion) ? null : input.CurrentVersion.Trim(),
                    LastKnownStatus = isWebDir ? ServiceStatusEnum.Unknown : ServiceStatusEnum.NotInstalled,
                    CreationTime = DateTime.Now,
                    CreatorId = _currentUser.Id
                };

                await InsertServiceEntityInShortTransactionUowAsync(entity, normalizedName, serviceName);

                // 5. 成功后删除已消费的 bootstrap 上传包
                FileSystemCleanupHelper.SafeDeleteFile(bootstrapZipPath);

                return MapToDto(entity);
            }
            catch
            {
                // 任何部署或入库失败均彻底回滚本次新建目录/已写入文件，不留残骸
                if (touchedWorkDir)
                {
                    RollbackDeployedWorkDirectory(fullWorkDir, workDirExistedBefore, firstNonExistentAncestor);
                }

                throw;
            }
            finally
            {
                FileSystemCleanupHelper.SafeDeleteDirectory(stagingDir);
            }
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

        private async Task<ManagedServiceEntity> GetRequiredEntityInShortUowAsync(Guid id)
        {
            if (_unitOfWorkManager == null)
            {
                return await GetRequiredEntityAsync(id);
            }

            using var uow = _unitOfWorkManager.Begin(
                new AbpUnitOfWorkOptions { IsTransactional = false },
                requiresNew: true);
            var db = await _repository.GetDbContextAsync();
            var entity = await db.Queryable<ManagedServiceEntity>()
                .Where(x => x.Id == id && !x.IsDeleted)
                .FirstAsync();
            await uow.CompleteAsync(CancellationToken.None);

            if (entity == null)
            {
                throw new UserFriendlyException("未找到指定的托管服务记录。");
            }

            return entity;
        }

        private async Task UpdateServiceControlStatusInShortUowAsync(
            ManagedServiceEntity entity,
            ServiceStatusEnum status,
            int? lastPid,
            DateTime checkTime,
            DateTime? startTime)
        {
            entity.LastKnownStatus = status;
            entity.LastPid = lastPid;
            entity.LastCheckTime = checkTime;
            if (startTime.HasValue)
            {
                entity.LastStartTime = startTime.Value;
            }

            async Task ExecuteUpdateAsync()
            {
                var db = await _repository.GetDbContextAsync();
                var update = db.Updateable<ManagedServiceEntity>()
                    .SetColumns(x => x.LastKnownStatus == status)
                    .SetColumns(x => x.LastPid == lastPid)
                    .SetColumns(x => x.LastCheckTime == checkTime);

                if (startTime.HasValue)
                {
                    var effectiveStartTime = startTime.Value;
                    update = update.SetColumns(x => x.LastStartTime == effectiveStartTime);
                }

                await update
                    .Where(x => x.Id == entity.Id && !x.IsDeleted)
                    .ExecuteCommandAsync();
            }

            if (_unitOfWorkManager == null)
            {
                await ExecuteUpdateAsync();
                return;
            }

            using var uow = _unitOfWorkManager.Begin(
                new AbpUnitOfWorkOptions { IsTransactional = false },
                requiresNew: true);
            await ExecuteUpdateAsync();
            await uow.CompleteAsync(CancellationToken.None);
        }

        private async Task<ServiceControlResultDto> FinalizeControlActionAsync(
            ManagedServiceEntity entity,
            string action,
            NssmCommandResult cmdResult,
            bool updateStartTime)
        {
            var statusResult = await _nssmExecutor.GetStatusAsync(entity.ServiceName);
            var checkTime = DateTime.Now;
            DateTime? startTime = updateStartTime ? checkTime : null;
            var isActiveState = statusResult.Status is ServiceStatusEnum.Running
                or ServiceStatusEnum.Starting
                or ServiceStatusEnum.Stopping
                or ServiceStatusEnum.Paused;
            var effectivePid = isActiveState && !string.Equals(action, "Restart", StringComparison.OrdinalIgnoreCase)
                ? entity.LastPid
                : null;

            await UpdateServiceControlStatusInShortUowAsync(
                entity,
                statusResult.Status,
                effectivePid,
                checkTime,
                startTime);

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

        internal sealed record ValidatedServiceExtensions(
            NormalizedHealthCheckConfig HealthCheck,
            int? MaxBackupsToKeep,
            string? EnvironmentVariablesJson,
            string ExitAction);

        internal static ValidatedServiceExtensions ValidateInput(ManagedServiceCreateUpdateInput input, string serviceName)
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

            var healthCheck = AppHealthProbe.ValidateAndNormalizeConfig(
                input.HealthCheckType,
                input.HealthCheckUrl,
                input.HealthCheckTcpHost,
                input.HealthCheckTcpPort,
                input.HealthCheckTimeoutSeconds,
                input.HealthCheckExpectedStatusCode);

            if (input.MaxBackupsToKeep.HasValue &&
                (input.MaxBackupsToKeep.Value < 1 || input.MaxBackupsToKeep.Value > 1000))
            {
                throw new UserFriendlyException("单服务保留备份上限 MaxBackupsToKeep 必须在 1~1000 之间。");
            }

            var exitAction = NssmExecutor.DefaultExitAction;
            string? envJson = null;
            if (!isWebDir)
            {
                exitAction = NssmExecutor.ValidateRestartPolicy(
                    input.StartMode,
                    input.RestartDelayMs,
                    input.ThrottleSeconds,
                    input.ExitAction);
                envJson = NormalizeEnvironmentVariablesJson(input.EnvironmentVariables, input.EnvironmentVariablesJson);
            }

            return new ValidatedServiceExtensions(
                healthCheck,
                input.MaxBackupsToKeep,
                envJson,
                exitAction);
        }

        private static string? NormalizeEnvironmentVariablesJson(
            List<ServiceEnvVarItem>? items,
            string? rawJson)
        {
            if (items != null)
            {
                return NssmExecutor.SerializeEnvironmentVariables(items);
            }

            if (!string.IsNullOrWhiteSpace(rawJson))
            {
                var parsed = NssmExecutor.ParseAndValidateEnvironmentVariablesJson(rawJson);
                return NssmExecutor.SerializeEnvironmentVariables(parsed);
            }

            return null;
        }

        private static List<ServiceEnvVarItem> DeserializeEnvironmentVariablesSafe(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<ServiceEnvVarItem>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<ServiceEnvVarItem>>(
                           json,
                           new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                       ?? new List<ServiceEnvVarItem>();
            }
            catch
            {
                return new List<ServiceEnvVarItem>();
            }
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
                HealthCheckType = entity.HealthCheckType,
                HealthCheckUrl = entity.HealthCheckUrl,
                HealthCheckTcpHost = entity.HealthCheckTcpHost,
                HealthCheckTcpPort = entity.HealthCheckTcpPort,
                HealthCheckTimeoutSeconds = entity.HealthCheckTimeoutSeconds <= 0
                    ? AppHealthProbeConsts.DefaultTimeoutSeconds
                    : entity.HealthCheckTimeoutSeconds,
                HealthCheckExpectedStatusCode = entity.HealthCheckExpectedStatusCode,
                MaxBackupsToKeep = entity.MaxBackupsToKeep,
                EnvironmentVariablesJson = entity.EnvironmentVariablesJson,
                EnvironmentVariables = DeserializeEnvironmentVariablesSafe(entity.EnvironmentVariablesJson),
                StartMode = entity.StartMode,
                RestartDelayMs = entity.RestartDelayMs,
                ThrottleSeconds = entity.ThrottleSeconds,
                ExitAction = string.IsNullOrWhiteSpace(entity.ExitAction)
                    ? NssmExecutor.DefaultExitAction
                    : entity.ExitAction,
                CurrentVersion = entity.CurrentVersion,
                LastKnownStatus = entity.LastKnownStatus,
                LastPid = entity.LastPid,
                LastCheckTime = entity.LastCheckTime,
                LastStartTime = entity.LastStartTime,
                CreationTime = entity.CreationTime,
                LastModificationTime = entity.LastModificationTime
            };
        }

        private static StartupProgramCandidateDto MapCandidateToDto(StartupProgramCandidate candidate)
        {
            return new StartupProgramCandidateDto
            {
                Kind = candidate.Kind,
                DisplayName = candidate.DisplayName,
                RelativePath = candidate.RelativePath,
                ExecutablePath = candidate.ExecutablePath,
                Arguments = candidate.Arguments,
                IsRecommended = candidate.IsRecommended,
                Reason = candidate.Reason
            };
        }

        private static IEnumerable<string> StripTopLevelFromPaths(IEnumerable<string> relativePaths)
        {
            foreach (var raw in relativePaths)
            {
                var normalized = raw.Replace('\\', '/').Trim('/');
                var slash = normalized.IndexOf('/');
                if (slash > 0 && slash < normalized.Length - 1)
                {
                    yield return normalized[(slash + 1)..];
                }
            }
        }

        private string ResolveControlledBootstrapPackagePath(string packagesRoot, string? packageToken)
        {
            if (string.IsNullOrWhiteSpace(packageToken) ||
                !Guid.TryParseExact(packageToken.Trim(), "N", out var parsedGuid))
            {
                throw new UserFriendlyException("非法的压缩包令牌 PackageToken，请重新上传压缩包。");
            }

            var normalizedToken = parsedGuid.ToString("N");
            var bootstrapDir = Path.GetFullPath(Path.Combine(packagesRoot, "bootstrap"));
            if (!_pathGuard.IsPathWithinRoot(bootstrapDir, packagesRoot, allowEqual: false) ||
                !Directory.Exists(bootstrapDir) ||
                FileSystemCleanupHelper.IsReparsePoint(bootstrapDir))
            {
                throw new UserFriendlyException("未找到已上传的建服压缩包，请重新上传。");
            }

            var prefix = normalizedToken + "_";
            var matches = Directory.EnumerateFiles(bootstrapDir, $"{prefix}*.zip", SearchOption.TopDirectoryOnly).ToList();
            if (matches.Count != 1)
            {
                throw new UserFriendlyException("压缩包令牌不存在或已失效，请重新上传压缩包。");
            }

            var matchedPath = Path.GetFullPath(matches[0]);
            if (!_pathGuard.IsPathWithinRoot(matchedPath, bootstrapDir, allowEqual: false) ||
                FileSystemCleanupHelper.IsReparsePoint(matchedPath))
            {
                throw new UserFriendlyException("安全拦截：建服压缩包路径不合法，已拒绝执行。");
            }

            return matchedPath;
        }

        private void CleanupExpiredBootstrapPackagesBestEffort(string packagesRoot)
        {
            try
            {
                var bootstrapDir = Path.GetFullPath(Path.Combine(packagesRoot, "bootstrap"));
                if (!_pathGuard.IsPathWithinRoot(bootstrapDir, packagesRoot, allowEqual: false) ||
                    !Directory.Exists(bootstrapDir) ||
                    FileSystemCleanupHelper.IsReparsePoint(bootstrapDir))
                {
                    return;
                }

                var cutoffUtc = _utcClock() - _options.GetUploadPackageTtl();
                foreach (var file in new DirectoryInfo(bootstrapDir).EnumerateFiles("*.zip"))
                {
                    if (FileSystemCleanupHelper.IsReparsePoint(file.FullName))
                    {
                        continue;
                    }

                    if (file.LastWriteTimeUtc < cutoffUtc)
                    {
                        FileSystemCleanupHelper.SafeDeleteFile(file.FullName);
                    }
                }
            }
            catch
            {
                // Best-effort cleanup
            }
        }

        internal void ValidateBootstrapWorkDirectorySafety(string rawWorkDir)
        {
            StartupProgramDetector.RejectDeviceNamespacePrefix(rawWorkDir, "工作目录");

            var root = Path.GetPathRoot(rawWorkDir);
            if (string.IsNullOrEmpty(root))
            {
                throw new UserFriendlyException("工作目录必须为合法的绝对路径。");
            }

            var isDrivePrefix = rawWorkDir.Length >= 2 &&
                                char.IsLetter(rawWorkDir[0]) &&
                                rawWorkDir[1] == ':';
            var colonCheckStart = isDrivePrefix ? 2 : 0;
            if (rawWorkDir.IndexOf(':', colonCheckStart) >= 0)
            {
                throw new UserFriendlyException("安全拦截：工作目录不允许包含冒号(:)/ADS 备用数据流。");
            }

            var remainder = rawWorkDir[root.Length..].TrimStart('\\', '/');
            if (!string.IsNullOrWhiteSpace(remainder))
            {
                _ = _pathGuard.ValidateRelativeSegments(remainder);
            }
        }

        private static void EnsureNoReparsePointOnTargetOrAncestors(string fullWorkDir)
            => FileSystemCleanupHelper.EnsureNoReparsePointOnTargetOrAncestors(fullWorkDir);

        private static string? FindFirstNonExistentAncestor(string fullWorkDir)
        {
            var root = Path.GetPathRoot(fullWorkDir);
            if (string.IsNullOrEmpty(root))
            {
                return null;
            }

            var relative = Path.GetRelativePath(root, fullWorkDir);
            if (relative == ".")
            {
                return null;
            }

            var current = root;
            foreach (var segment in relative.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries))
            {
                current = Path.Combine(current, segment);
                if (!Directory.Exists(current))
                {
                    return current;
                }
            }

            return null;
        }

        private static void RollbackDeployedWorkDirectory(
            string fullWorkDir,
            bool workDirExistedBefore,
            string? firstNonExistentAncestor)
        {
            try
            {
                if (!Directory.Exists(fullWorkDir) || FileSystemCleanupHelper.IsReparsePoint(fullWorkDir))
                {
                    return;
                }

                if (!workDirExistedBefore)
                {
                    FileSystemCleanupHelper.SafeDeleteDirectory(fullWorkDir);

                    // 向上清理本次一并新建的空父目录（止步于 firstNonExistentAncestor）
                    if (!string.IsNullOrWhiteSpace(firstNonExistentAncestor))
                    {
                        var current = Path.GetDirectoryName(fullWorkDir);
                        var stopFull = Path.TrimEndingDirectorySeparator(Path.GetFullPath(firstNonExistentAncestor));
                        while (!string.IsNullOrWhiteSpace(current))
                        {
                            var normalizedCurrent = Path.TrimEndingDirectorySeparator(Path.GetFullPath(current));
                            if (Directory.Exists(normalizedCurrent) &&
                                !FileSystemCleanupHelper.IsReparsePoint(normalizedCurrent) &&
                                !Directory.EnumerateFileSystemEntries(normalizedCurrent).Any())
                            {
                                try
                                {
                                    Directory.Delete(normalizedCurrent, recursive: false);
                                }
                                catch
                                {
                                    break;
                                }
                            }
                            else
                            {
                                break;
                            }

                            if (string.Equals(normalizedCurrent, stopFull, StringComparison.OrdinalIgnoreCase))
                            {
                                break;
                            }

                            current = Path.GetDirectoryName(normalizedCurrent);
                        }
                    }
                }
                else
                {
                    // 原先存在空目录：仅清理本次写入的子文件/子目录，保持原空目录本身存在
                    foreach (var entry in new DirectoryInfo(fullWorkDir).EnumerateFileSystemInfos())
                    {
                        if (entry is DirectoryInfo subDir)
                        {
                            FileSystemCleanupHelper.SafeDeleteDirectory(subDir.FullName);
                        }
                        else
                        {
                            FileSystemCleanupHelper.SafeDeleteFile(entry.FullName);
                        }
                    }
                }
            }
            catch
            {
                // 忽略回滚清理次生异常
            }
        }

        private async Task<bool> CheckActiveServiceNameExistsInShortUowAsync(string normalizedName)
        {
            if (_unitOfWorkManager == null)
            {
                var db = _repository._Db;
                return await db.Queryable<ManagedServiceEntity>()
                    .Where(x => !x.IsDeleted &&
                                (x.NormalizedServiceName == normalizedName ||
                                 x.ServiceName.ToUpper() == normalizedName))
                    .AnyAsync();
            }

            using var uow = _unitOfWorkManager.Begin(
                new AbpUnitOfWorkOptions { IsTransactional = false },
                requiresNew: true);
            var dbCtx = await _repository.GetDbContextAsync();
            var exists = await dbCtx.Queryable<ManagedServiceEntity>()
                .Where(x => !x.IsDeleted &&
                            (x.NormalizedServiceName == normalizedName ||
                             x.ServiceName.ToUpper() == normalizedName))
                .AnyAsync();
            await uow.CompleteAsync(CancellationToken.None);
            return exists;
        }

        private async Task InsertServiceEntityInShortTransactionUowAsync(
            ManagedServiceEntity entity,
            string normalizedName,
            string serviceName)
        {
            if (_unitOfWorkManager == null)
            {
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

                    await db.Deleteable<ManagedServiceEntity>()
                        .Where(x => x.IsDeleted &&
                                    (x.NormalizedServiceName == normalizedName ||
                                     x.ServiceName.ToUpper() == normalizedName))
                        .ExecuteCommandAsync();

                    await _repository.InsertAsync(entity);
                });
                return;
            }

            using var uow = _unitOfWorkManager.Begin(
                new AbpUnitOfWorkOptions { IsTransactional = true },
                requiresNew: true);
            var dbCtx = await _repository.GetDbContextAsync();
            await ExecuteInTransactionAsync(dbCtx, async () =>
            {
                var activeExists = await dbCtx.Queryable<ManagedServiceEntity>()
                    .Where(x => !x.IsDeleted &&
                                (x.NormalizedServiceName == normalizedName ||
                                 x.ServiceName.ToUpper() == normalizedName))
                    .AnyAsync();
                if (activeExists)
                {
                    throw new UserFriendlyException($"服务名 \"{serviceName}\" 已存在（服务名不区分大小写），请使用其他服务名。");
                }

                await dbCtx.Deleteable<ManagedServiceEntity>()
                    .Where(x => x.IsDeleted &&
                                (x.NormalizedServiceName == normalizedName ||
                                 x.ServiceName.ToUpper() == normalizedName))
                    .ExecuteCommandAsync();

                await _repository.InsertAsync(entity);
            });
            await uow.CompleteAsync(CancellationToken.None);
        }
    }
}
