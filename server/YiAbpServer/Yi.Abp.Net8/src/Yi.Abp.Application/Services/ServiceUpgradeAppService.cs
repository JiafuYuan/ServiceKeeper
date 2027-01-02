using System.Text;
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
using Yi.Abp.Domain.Shared.Options;
using Yi.Framework.Rbac.Domain.Authorization;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.Application.Services
{
    /// <summary>
    /// ServiceKeeper 托管服务日期备份安全升级与一键回滚应用服务
    /// </summary>
    [Authorize]
    [Route("api/app/service-upgrade")]
    public class ServiceUpgradeAppService : ApplicationService, IServiceUpgradeAppService
    {
        private const int UploadStreamBufferSize = 81920;

        private static readonly JsonSerializerOptions ReadJsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private static readonly JsonSerializerOptions WriteJsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepository;
        private readonly ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> _upgradeLogRepository;
        private readonly IPackageValidator _packageValidator;
        private readonly IServiceBackupManager _backupManager;
        private readonly IServiceUpgradeManager _upgradeManager;
        private readonly IPathGuard _pathGuard;
        private readonly ICurrentUser _currentUser;
        private readonly ServiceKeeperOptions _options;
        private readonly IUnitOfWorkManager? _unitOfWorkManager;
        private readonly IServiceUpgradeLockRegistry _lockRegistry;
        private readonly IUpgradeBackgroundRunner? _backgroundRunner;
        private readonly IGuidGenerator _guidGenerator;
        private readonly Func<DateTime> _utcClock;

        [ActivatorUtilitiesConstructor]
        public ServiceUpgradeAppService(
            ISqlSugarRepository<ManagedServiceEntity, Guid> serviceRepository,
            ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> upgradeLogRepository,
            IPackageValidator packageValidator,
            IServiceBackupManager backupManager,
            IServiceUpgradeManager upgradeManager,
            IPathGuard pathGuard,
            ICurrentUser currentUser,
            IOptions<ServiceKeeperOptions> options,
            IUnitOfWorkManager unitOfWorkManager,
            IServiceUpgradeLockRegistry lockRegistry,
            IUpgradeBackgroundRunner backgroundRunner,
            IGuidGenerator guidGenerator)
            : this(
                serviceRepository,
                upgradeLogRepository,
                packageValidator,
                backupManager,
                upgradeManager,
                pathGuard,
                currentUser,
                options,
                unitOfWorkManager,
                utcClock: null,
                lockRegistry: lockRegistry,
                backgroundRunner: backgroundRunner,
                guidGenerator: guidGenerator)
        {
        }

        internal ServiceUpgradeAppService(
            ISqlSugarRepository<ManagedServiceEntity, Guid> serviceRepository,
            ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> upgradeLogRepository,
            IPackageValidator packageValidator,
            IServiceBackupManager backupManager,
            IServiceUpgradeManager upgradeManager,
            IPathGuard pathGuard,
            ICurrentUser currentUser,
            IOptions<ServiceKeeperOptions> options,
            IUnitOfWorkManager? unitOfWorkManager = null,
            Func<DateTime>? utcClock = null,
            IServiceUpgradeLockRegistry? lockRegistry = null,
            IUpgradeBackgroundRunner? backgroundRunner = null,
            IGuidGenerator? guidGenerator = null)
        {
            _serviceRepository = serviceRepository;
            _upgradeLogRepository = upgradeLogRepository;
            _packageValidator = packageValidator;
            _backupManager = backupManager;
            _upgradeManager = upgradeManager;
            _pathGuard = pathGuard;
            _currentUser = currentUser;
            _options = options.Value;
            _unitOfWorkManager = unitOfWorkManager;
            _utcClock = utcClock ?? (() => DateTime.UtcNow);
            _lockRegistry = lockRegistry ?? new ServiceUpgradeLockRegistry();
            _backgroundRunner = backgroundRunner;
            _guidGenerator = guidGenerator ?? SimpleFallbackGuidGenerator.Instance;
        }

        [HttpPost("{serviceId:guid}/upload-package")]
        [Permission(ServiceKeeperPermissions.UpgradeExecute)]
        public async Task<UploadedPackageDto> UploadPackageAsync(
            [FromRoute] Guid serviceId,
            IFormFile file)
        {
            await GetRequiredServiceAsync(serviceId);

            if (file == null || file.Length <= 0)
            {
                throw new UserFriendlyException("请上传非空的 .zip 升级包文件。");
            }

            var rawFileName = Path.GetFileName(file.FileName ?? string.Empty);
            if (string.IsNullOrWhiteSpace(rawFileName) ||
                !rawFileName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                throw new UserFriendlyException("仅支持上传 .zip 格式的升级包文件。");
            }

            var maxPackageBytes = _options.GetMaxPackageSizeBytes();
            if (file.Length > maxPackageBytes)
            {
                throw new UserFriendlyException(
                    $"升级包大小超过配置上限（{_options.MaxPackageSizeMb} MB）。");
            }

            var packagesRoot = Path.TrimEndingDirectorySeparator(_options.ResolvePackagesRootDir());
            CleanupExpiredUploadsBestEffort(packagesRoot);

            var serviceUploadDir = Path.GetFullPath(Path.Combine(packagesRoot, "uploads", serviceId.ToString("N")));
            if (!_pathGuard.IsPathWithinRoot(serviceUploadDir, packagesRoot, allowEqual: false))
            {
                throw new UserFriendlyException("安全拦截：上传目录越出 packages 根目录边界。");
            }

            Directory.CreateDirectory(serviceUploadDir);

            var packageToken = Guid.NewGuid().ToString("N");
            var safeFileName = SanitizeZipFileName(rawFileName);
            var savedFilePath = Path.GetFullPath(Path.Combine(serviceUploadDir, $"{packageToken}_{safeFileName}"));

            if (!_pathGuard.IsPathWithinRoot(savedFilePath, serviceUploadDir, allowEqual: false))
            {
                throw new UserFriendlyException("安全拦截：上传文件路径越出受控目录边界。");
            }

            try
            {
                // 流式落盘并在写入过程实时强制上限（防止声明 Content-Length 与实际流大小不一致）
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
                                $"升级包大小超过配置上限（{_options.MaxPackageSizeMb} MB），已中止接收并清理残片。");
                        }

                        await outputStream.WriteAsync(buffer.AsMemory(0, bytesRead));
                    }
                }

                // 立即执行完整安全预检（ZIP 结构 / ZipSlip / ZipBomb / 大小写冲突 / 顶层目录分析）
                var validation = await _packageValidator.ValidateAsync(savedFilePath, stripTopLevelDirectory: false);

                return new UploadedPackageDto
                {
                    PackageToken = packageToken,
                    FileName = safeFileName,
                    SizeBytes = validation.SizeBytes,
                    Sha256 = validation.Sha256,
                    EntryCount = validation.EntryCount,
                    TopLevelEntries = validation.TopLevelEntries,
                    SuggestedStripTopLevel = validation.SuggestedStripTopLevel
                };
            }
            catch
            {
                SafeDeleteFile(savedFilePath);
                throw;
            }
        }

        [HttpPost("{serviceId:guid}/execute")]
        [Permission(ServiceKeeperPermissions.UpgradeExecute)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<ServiceUpgradeLogDetailDto> ExecuteAsync(
            [FromRoute] Guid serviceId,
            [FromBody] ExecuteUpgradeInput input)
        {
            if (input == null)
            {
                throw new UserFriendlyException("升级请求参数不能为空。");
            }

            NssmExecutor.ValidateNoControlChars(input.TargetVersion, "目标版本号");

            var packagesRoot = Path.TrimEndingDirectorySeparator(_options.ResolvePackagesRootDir());
            CleanupExpiredUploadsBestEffort(packagesRoot);

            var service = await GetRequiredServiceInShortUowAsync(serviceId);
            var (resolvedPackagePath, displayFileName, isUploadedPackage) = ResolveControlledPackagePath(serviceId, input);

            var log = await _upgradeManager.UpgradeAsync(new UpgradeExecutionRequest
            {
                Service = service,
                PackageZipPath = resolvedPackagePath,
                OriginalPackageFileName = displayFileName,
                TargetVersion = input.TargetVersion,
                StripTopLevelDirectory = input.StripTopLevelDirectory,
                AutoRollbackOnFailOverride = input.AutoRollbackOnFail,
                IncrementalOverlay = input.IncrementalOverlay,
                OperatorName = ResolveOperatorName(),
                OperatorId = _currentUser.Id
            });

            if (isUploadedPackage && log.Status == UpgradeStatusEnum.Succeeded)
            {
                SafeDeleteFile(resolvedPackagePath);
                TryDeleteEmptyUploadSubdir(Path.GetDirectoryName(resolvedPackagePath), packagesRoot);
            }

            return MapToDetailDto(log);
        }

        [HttpPost("{serviceId:guid}/execute-async")]
        [Permission(ServiceKeeperPermissions.UpgradeExecute)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<UpgradeAsyncAcceptedDto> ExecuteAsyncAsync(
            [FromRoute] Guid serviceId,
            [FromBody] ExecuteUpgradeInput input)
        {
            if (input == null)
            {
                throw new UserFriendlyException("升级请求参数不能为空。");
            }

            if (_backgroundRunner == null)
            {
                throw new UserFriendlyException("异步升级后台执行器未就绪，请检查服务配置。");
            }

            NssmExecutor.ValidateNoControlChars(input.TargetVersion, "目标版本号");

            var packagesRoot = Path.TrimEndingDirectorySeparator(_options.ResolvePackagesRootDir());
            CleanupExpiredUploadsBestEffort(packagesRoot);

            var service = await GetRequiredServiceInShortUowAsync(serviceId);
            NssmExecutor.ValidateServiceName(service.ServiceName);
            _ = _pathGuard.ValidateRootDirectory(service.WorkDirectory);
            var (resolvedPackagePath, displayFileName, isUploadedPackage) = ResolveControlledPackagePath(serviceId, input);

            // 立即非阻塞获取服务级互斥锁，冲突时即时拒绝，绝不创建冗余 Pending 日志
            if (!_lockRegistry.TryAcquire(service.Id))
            {
                throw new UserFriendlyException(
                    $"服务 \"{service.ServiceName}\" 正在执行升级或回滚任务，请等待当前操作完成后再试。");
            }

            var logId = _guidGenerator.Create();
            var startedAt = DateTime.Now;
            var operatorName = ResolveOperatorName();
            var operatorId = _currentUser.Id;
            var logInserted = false;

            try
            {
                var initialSteps = new List<UpgradeStepRecord>
                {
                    new()
                    {
                        StepName = "任务已受理",
                        Stage = UpgradeStatusEnum.Pending.ToString(),
                        StartedAt = startedAt,
                        FinishedAt = startedAt,
                        IsSuccess = true,
                        Message = "异步升级任务已受理，正在启动后台执行。"
                    }
                };

                var initialLog = new ServiceUpgradeLogEntity(logId)
                {
                    ServiceId = service.Id,
                    ServiceName = service.ServiceName,
                    OperationType = UpgradeOperationTypeEnum.Upgrade,
                    PackageFileName = displayFileName,
                    TargetVersion = string.IsNullOrWhiteSpace(input.TargetVersion) ? null : input.TargetVersion.Trim(),
                    Status = UpgradeStatusEnum.Pending,
                    StepsLogJson = JsonSerializer.Serialize(initialSteps, WriteJsonOptions),
                    SkippedFilesJson = "[]",
                    AutoRolledBack = false,
                    StartedAt = startedAt,
                    OperatorName = operatorName,
                    CreatorId = operatorId,
                    CreationTime = startedAt
                };

                await InsertUpgradeLogInShortUowAsync(initialLog);
                logInserted = true;

                _backgroundRunner.EnqueueUpgrade(new AsyncUpgradeWorkItem
                {
                    UpgradeLogId = logId,
                    IsUploadedPackage = isUploadedPackage,
                    PackagesRoot = packagesRoot,
                    Request = new UpgradeExecutionRequest
                    {
                        Service = service,
                        PackageZipPath = resolvedPackagePath,
                        OriginalPackageFileName = displayFileName,
                        TargetVersion = input.TargetVersion,
                        StripTopLevelDirectory = input.StripTopLevelDirectory,
                        AutoRollbackOnFailOverride = input.AutoRollbackOnFail,
                        IncrementalOverlay = input.IncrementalOverlay,
                        OperatorName = operatorName,
                        OperatorId = operatorId,
                        ExistingLogId = logId,
                        LockAlreadyAcquired = true,
                        InitialSteps = initialSteps
                    }
                });

                return new UpgradeAsyncAcceptedDto
                {
                    UpgradeLogId = logId,
                    ServiceId = service.Id,
                    ServiceName = service.ServiceName,
                    OperationType = UpgradeOperationTypeEnum.Upgrade,
                    Status = UpgradeStatusEnum.Pending,
                    StartedAt = startedAt
                };
            }
            catch (Exception ex)
            {
                if (logInserted)
                {
                    await TryMarkLogFailedInShortUowAsync(logId, ex.Message, operatorId);
                }

                _lockRegistry.Release(service.Id);
                throw;
            }
        }

        [HttpGet("{serviceId:guid}/backups")]
        [Permission(ServiceKeeperPermissions.UpgradeList)]
        public async Task<List<ServiceBackupItemDto>> GetBackupsAsync([FromRoute] Guid serviceId)
        {
            var service = await GetRequiredServiceAsync(serviceId);
            var backups = await _backupManager.ListBackupsAsync(service.ServiceName);

            return backups.Select(b => new ServiceBackupItemDto
            {
                BackupId = b.BackupId,
                ServiceName = b.ServiceName,
                DisplayName = b.DisplayName,
                Version = b.Version,
                CreatedAt = b.CreatedAt,
                FileCount = b.FileCount,
                ArchiveSizeBytes = b.ArchiveSizeBytes,
                ArchiveSha256 = b.ArchiveSha256,
                RelativePath = b.RelativePath,
                HasValidArchive = b.HasValidArchive
            }).ToList();
        }

        [HttpPost("{serviceId:guid}/rollback")]
        [Permission(ServiceKeeperPermissions.UpgradeRollback)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<ServiceUpgradeLogDetailDto> RollbackAsync(
            [FromRoute] Guid serviceId,
            [FromBody] ExecuteRollbackInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.BackupId))
            {
                throw new UserFriendlyException("请指定要回滚的历史备份标识 BackupId。");
            }

            var service = await GetRequiredServiceInShortUowAsync(serviceId);
            var log = await _upgradeManager.RollbackAsync(new RollbackExecutionRequest
            {
                Service = service,
                BackupId = input.BackupId.Trim(),
                RestorePreservedFiles = input.RestorePreservedFiles,
                OperatorName = ResolveOperatorName(),
                OperatorId = _currentUser.Id
            });

            return MapToDetailDto(log);
        }

        [HttpPost("{serviceId:guid}/rollback-async")]
        [Permission(ServiceKeeperPermissions.UpgradeRollback)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<UpgradeAsyncAcceptedDto> RollbackAsyncAsync(
            [FromRoute] Guid serviceId,
            [FromBody] ExecuteRollbackInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.BackupId))
            {
                throw new UserFriendlyException("请指定要回滚的历史备份标识 BackupId。");
            }

            if (_backgroundRunner == null)
            {
                throw new UserFriendlyException("异步回滚后台执行器未就绪，请检查服务配置。");
            }

            var service = await GetRequiredServiceInShortUowAsync(serviceId);
            NssmExecutor.ValidateServiceName(service.ServiceName);
            _ = _pathGuard.ValidateRootDirectory(service.WorkDirectory);

            var trimmedBackupId = input.BackupId.Trim();
            var verifiedBackup = await _backupManager.VerifyAndGetBackupArchiveAsync(
                service.ServiceName,
                trimmedBackupId);

            if (!_lockRegistry.TryAcquire(service.Id))
            {
                throw new UserFriendlyException(
                    $"服务 \"{service.ServiceName}\" 正在执行升级或回滚任务，请等待当前操作完成后再试。");
            }

            var logId = _guidGenerator.Create();
            var startedAt = DateTime.Now;
            var operatorName = ResolveOperatorName();
            var operatorId = _currentUser.Id;
            var logInserted = false;

            try
            {
                var initialSteps = new List<UpgradeStepRecord>
                {
                    new()
                    {
                        StepName = "任务已受理",
                        Stage = UpgradeStatusEnum.Pending.ToString(),
                        StartedAt = startedAt,
                        FinishedAt = startedAt,
                        IsSuccess = true,
                        Message = $"异步回滚任务已受理（目标备份：{trimmedBackupId}），正在启动后台执行。"
                    }
                };

                var initialLog = new ServiceUpgradeLogEntity(logId)
                {
                    ServiceId = service.Id,
                    ServiceName = service.ServiceName,
                    OperationType = UpgradeOperationTypeEnum.Rollback,
                    PackageFileName = ServiceBackupManager.BackupArchiveFileName,
                    PackageSizeBytes = verifiedBackup.ArchiveSizeBytes,
                    PackageSha256 = verifiedBackup.ArchiveSha256,
                    TargetVersion = verifiedBackup.Manifest?.Version,
                    BackupPath = verifiedBackup.RelativeBackupPath,
                    Status = UpgradeStatusEnum.Pending,
                    StepsLogJson = JsonSerializer.Serialize(initialSteps, WriteJsonOptions),
                    SkippedFilesJson = "[]",
                    AutoRolledBack = false,
                    StartedAt = startedAt,
                    OperatorName = operatorName,
                    CreatorId = operatorId,
                    CreationTime = startedAt
                };

                await InsertUpgradeLogInShortUowAsync(initialLog);
                logInserted = true;

                _backgroundRunner.EnqueueRollback(new AsyncRollbackWorkItem
                {
                    UpgradeLogId = logId,
                    Request = new RollbackExecutionRequest
                    {
                        Service = service,
                        BackupId = trimmedBackupId,
                        RestorePreservedFiles = input.RestorePreservedFiles,
                        OperatorName = operatorName,
                        OperatorId = operatorId,
                        ExistingLogId = logId,
                        LockAlreadyAcquired = true,
                        InitialSteps = initialSteps
                    }
                });

                return new UpgradeAsyncAcceptedDto
                {
                    UpgradeLogId = logId,
                    ServiceId = service.Id,
                    ServiceName = service.ServiceName,
                    OperationType = UpgradeOperationTypeEnum.Rollback,
                    Status = UpgradeStatusEnum.Pending,
                    StartedAt = startedAt
                };
            }
            catch (Exception ex)
            {
                if (logInserted)
                {
                    await TryMarkLogFailedInShortUowAsync(logId, ex.Message, operatorId);
                }

                _lockRegistry.Release(service.Id);
                throw;
            }
        }

        [HttpGet("logs")]
        [Permission(ServiceKeeperPermissions.UpgradeList)]
        public async Task<PagedResultDto<ServiceUpgradeLogDto>> GetLogsAsync(
            [FromQuery] ServiceUpgradeLogGetListInput input)
        {
            input ??= new ServiceUpgradeLogGetListInput();
            var pageIndex = input.SkipCount <= 0 ? 1 : input.SkipCount;
            var pageSize = input.MaxResultCount <= 0 ? 20 : Math.Min(input.MaxResultCount, 200);
            var keyword = input.Keyword?.Trim();

            RefAsync<int> total = 0;
            var entities = await _upgradeLogRepository._DbQueryable
                .WhereIF(input.ServiceId.HasValue, x => x.ServiceId == input.ServiceId!.Value)
                .WhereIF(input.OperationType.HasValue, x => x.OperationType == input.OperationType!.Value)
                .WhereIF(input.Status.HasValue, x => x.Status == input.Status!.Value)
                .WhereIF(!string.IsNullOrWhiteSpace(keyword),
                    x => x.ServiceName.Contains(keyword!) ||
                         (x.PackageFileName != null && x.PackageFileName.Contains(keyword!)) ||
                         (x.TargetVersion != null && x.TargetVersion.Contains(keyword!)) ||
                         (x.OperatorName != null && x.OperatorName.Contains(keyword!)) ||
                         (x.ErrorMessage != null && x.ErrorMessage.Contains(keyword!)))
                .OrderByDescending(x => x.StartedAt)
                .ToPageListAsync(pageIndex, pageSize, total);

            var items = entities.Select(MapToSummaryDto).ToList();
            return new PagedResultDto<ServiceUpgradeLogDto>(total, items);
        }

        [HttpGet("logs/{id:guid}")]
        [Permission(ServiceKeeperPermissions.UpgradeList)]
        public async Task<ServiceUpgradeLogDetailDto> GetLogDetailAsync([FromRoute] Guid id)
        {
            var entity = await _upgradeLogRepository.GetFirstAsync(x => x.Id == id);
            if (entity == null)
            {
                throw new UserFriendlyException("未找到指定的升级/回滚日志记录。");
            }

            return MapToDetailDto(entity);
        }

        [HttpGet("logs/{id:guid}/progress")]
        [Permission(ServiceKeeperPermissions.UpgradeList)]
        public async Task<UpgradeProgressDto> GetLogProgressAsync([FromRoute] Guid id)
        {
            var entity = await _upgradeLogRepository.GetFirstAsync(x => x.Id == id);
            if (entity == null)
            {
                throw new UserFriendlyException("未找到指定的升级/回滚日志记录。");
            }

            var service = await _serviceRepository.GetFirstAsync(x => x.Id == entity.ServiceId);
            var healthCheckType = service?.HealthCheckType ?? HealthCheckTypeEnum.None;
            var healthCheckSeconds = service == null
                ? _options.DefaultHealthCheckSeconds
                : (service.DeployMode == ServiceDeployModeEnum.WebDirectory && healthCheckType == HealthCheckTypeEnum.None
                    ? 0
                    : Math.Max(0, service.HealthCheckSeconds));

            var steps = DeserializeSteps(entity.StepsLogJson);
            var skippedFiles = DeserializeSkippedFiles(entity.SkippedFilesJson);
            var isTerminal = entity.Status is UpgradeStatusEnum.Succeeded
                or UpgradeStatusEnum.Failed
                or UpgradeStatusEnum.RolledBack;

            int? healthRemaining = null;
            if (entity.Status == UpgradeStatusEnum.HealthChecking && healthCheckSeconds > 0)
            {
                var healthStep = steps.LastOrDefault(s =>
                    string.Equals(s.Stage, nameof(UpgradeStatusEnum.HealthChecking), StringComparison.OrdinalIgnoreCase));
                if (healthStep != null)
                {
                    var elapsedSeconds = (DateTime.Now - healthStep.StartedAt).TotalSeconds;
                    healthRemaining = Math.Max(0, (int)Math.Ceiling(healthCheckSeconds - elapsedSeconds));
                }
                else
                {
                    healthRemaining = healthCheckSeconds;
                }
            }

            var durationMs = isTerminal
                ? entity.DurationMs
                : Math.Max(0L, (long)(DateTime.Now - entity.StartedAt).TotalMilliseconds);

            return new UpgradeProgressDto
            {
                UpgradeLogId = entity.Id,
                ServiceId = entity.ServiceId,
                ServiceName = entity.ServiceName,
                DeployMode = service?.DeployMode ?? ServiceDeployModeEnum.WindowsService,
                HealthCheckType = healthCheckType,
                OperationType = entity.OperationType,
                Status = entity.Status,
                IsTerminal = isTerminal,
                CurrentStageIndex = ResolveCurrentStageIndex(entity.Status, steps),
                TotalStages = 6,
                HealthCheckSeconds = healthCheckSeconds,
                HealthCheckRemainingSeconds = healthRemaining,
                BackupPath = entity.BackupPath,
                AutoRolledBack = entity.AutoRolledBack,
                ErrorMessage = entity.ErrorMessage,
                DurationMs = durationMs,
                StartedAt = entity.StartedAt,
                FinishedAt = entity.FinishedAt,
                TargetVersion = entity.TargetVersion,
                PackageFileName = entity.PackageFileName,
                Steps = MapStepsToDto(steps),
                SkippedFiles = skippedFiles.Select(f => new SkippedPreserveFileDto
                {
                    RelativePath = f.RelativePath,
                    Action = f.Action,
                    NewFileRelativePath = f.NewFileRelativePath
                }).ToList()
            };
        }

        private (string FullPath, string DisplayFileName, bool IsUploadedPackage) ResolveControlledPackagePath(
            Guid serviceId,
            ExecuteUpgradeInput input)
        {
            var packagesRoot = Path.TrimEndingDirectorySeparator(_options.ResolvePackagesRootDir());

            if (!string.IsNullOrWhiteSpace(input.PackageToken))
            {
                var rawToken = input.PackageToken.Trim();
                if (!Guid.TryParseExact(rawToken, "N", out var parsedGuid))
                {
                    throw new UserFriendlyException("非法的升级包令牌 PackageToken，请重新上传升级包。");
                }

                var normalizedToken = parsedGuid.ToString("N");
                var serviceUploadDir = Path.GetFullPath(Path.Combine(packagesRoot, "uploads", serviceId.ToString("N")));
                if (!_pathGuard.IsPathWithinRoot(serviceUploadDir, packagesRoot, allowEqual: false) ||
                    !Directory.Exists(serviceUploadDir) ||
                    IsReparsePoint(serviceUploadDir))
                {
                    throw new UserFriendlyException("未找到对应服务的已上传升级包，请重新上传。");
                }

                var prefix = normalizedToken + "_";
                var matches = Directory.EnumerateFiles(serviceUploadDir, $"{prefix}*.zip", SearchOption.TopDirectoryOnly)
                    .ToList();
                if (matches.Count != 1)
                {
                    throw new UserFriendlyException("升级包令牌不存在或已失效，请重新上传升级包。");
                }

                var matchedPath = Path.GetFullPath(matches[0]);
                if (!_pathGuard.IsPathWithinRoot(matchedPath, serviceUploadDir, allowEqual: false) ||
                    IsReparsePoint(matchedPath))
                {
                    throw new UserFriendlyException("安全拦截：升级包路径不合法，已拒绝执行。");
                }

                var fileName = Path.GetFileName(matchedPath);
                var displayFileName = fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                    ? fileName[prefix.Length..]
                    : fileName;

                return (matchedPath, displayFileName, true);
            }

            if (!string.IsNullOrWhiteSpace(input.PackageRelativePath))
            {
                var segments = _pathGuard.ValidateRelativeSegments(input.PackageRelativePath);
                if (segments.Length == 0)
                {
                    throw new UserFriendlyException("升级包相对路径不能为空。");
                }

                if (string.Equals(segments[0], "uploads", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(segments[0], "staging", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(segments[0], "bootstrap", StringComparison.OrdinalIgnoreCase))
                {
                    throw new UserFriendlyException(
                        "安全拦截：不允许通过 PackageRelativePath 访问受控内部目录（uploads / staging / bootstrap），请使用上传接口返回的 PackageToken。");
                }

                if (!Directory.Exists(packagesRoot))
                {
                    throw new UserFriendlyException("packages 升级包沙箱目录不存在，请先上传升级包。");
                }

                // 严格通过 PathGuard 锁定在 packagesRoot 内（严禁宿主机任意绝对路径或 .. 穿越）
                var resolved = _pathGuard.ResolveFilePath(packagesRoot, input.PackageRelativePath);
                if (!resolved.FullPath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                {
                    throw new UserFriendlyException("仅支持选择 .zip 格式的升级包文件。");
                }

                if (!File.Exists(resolved.FullPath))
                {
                    throw new UserFriendlyException($"升级包不存在：{resolved.RelativePath}");
                }

                return (resolved.FullPath, Path.GetFileName(resolved.FullPath), false);
            }

            throw new UserFriendlyException("请先上传升级包（提供 PackageToken）后再执行升级。");
        }

        private async Task<ManagedServiceEntity> GetRequiredServiceInShortUowAsync(Guid serviceId)
        {
            if (_unitOfWorkManager == null)
            {
                return await GetRequiredServiceAsync(serviceId);
            }

            using var uow = _unitOfWorkManager.Begin(
                new AbpUnitOfWorkOptions { IsTransactional = false },
                requiresNew: true);
            var entity = await GetRequiredServiceAsync(serviceId);
            await uow.CompleteAsync(CancellationToken.None);
            return entity;
        }

        private void CleanupExpiredUploadsBestEffort(string packagesRoot)
        {
            try
            {
                var uploadsRoot = Path.GetFullPath(Path.Combine(packagesRoot, "uploads"));
                if (!_pathGuard.IsPathWithinRoot(uploadsRoot, packagesRoot, allowEqual: false) ||
                    !Directory.Exists(uploadsRoot) ||
                    IsReparsePoint(uploadsRoot))
                {
                    return;
                }

                var cutoffUtc = _utcClock() - _options.GetUploadPackageTtl();
                var uploadsDirInfo = new DirectoryInfo(uploadsRoot);

                foreach (var entry in uploadsDirInfo.EnumerateFileSystemInfos())
                {
                    FileAttributes attrs;
                    try
                    {
                        attrs = entry.Attributes;
                    }
                    catch
                    {
                        continue;
                    }

                    if ((attrs & FileAttributes.ReparsePoint) != 0)
                    {
                        continue;
                    }

                    if (entry is FileInfo rootFile)
                    {
                        if (rootFile.LastWriteTimeUtc < cutoffUtc)
                        {
                            SafeDeleteFile(rootFile.FullName);
                        }

                        continue;
                    }

                    if (entry is DirectoryInfo subDir)
                    {
                        foreach (var file in subDir.EnumerateFiles())
                        {
                            if (IsReparsePoint(file.FullName))
                            {
                                continue;
                            }

                            if (file.LastWriteTimeUtc < cutoffUtc)
                            {
                                SafeDeleteFile(file.FullName);
                            }
                        }

                        TryDeleteEmptyUploadSubdir(subDir.FullName, packagesRoot);
                    }
                }
            }
            catch
            {
                // Best-effort cleanup; ignore transient IO/permission errors
            }
        }

        private void TryDeleteEmptyUploadSubdir(string? dirPath, string packagesRoot)
        {
            if (string.IsNullOrWhiteSpace(dirPath))
            {
                return;
            }

            try
            {
                var uploadsRoot = Path.GetFullPath(Path.Combine(packagesRoot, "uploads"));
                var fullDir = Path.GetFullPath(dirPath);
                if (!_pathGuard.IsPathWithinRoot(fullDir, uploadsRoot, allowEqual: false) ||
                    !Directory.Exists(fullDir) ||
                    IsReparsePoint(fullDir))
                {
                    return;
                }

                if (!Directory.EnumerateFileSystemEntries(fullDir).Any())
                {
                    FileSystemCleanupHelper.ClearReadOnlyAttribute(fullDir);
                    Directory.Delete(fullDir, recursive: false);
                }
            }
            catch
            {
            }
        }

        private async Task<ManagedServiceEntity> GetRequiredServiceAsync(Guid serviceId)
        {
            var entity = await _serviceRepository.GetFirstAsync(x => x.Id == serviceId && !x.IsDeleted);
            if (entity == null)
            {
                throw new UserFriendlyException("未找到指定的托管服务记录。");
            }

            return entity;
        }

        private string ResolveOperatorName()
        {
            if (!string.IsNullOrWhiteSpace(_currentUser.UserName))
            {
                return _currentUser.UserName!;
            }

            if (!string.IsNullOrWhiteSpace(_currentUser.Name))
            {
                return _currentUser.Name!;
            }

            return "system";
        }

        private static ServiceUpgradeLogDto MapToSummaryDto(ServiceUpgradeLogEntity entity)
        {
            var skippedFiles = DeserializeSkippedFiles(entity.SkippedFilesJson);
            return new ServiceUpgradeLogDto
            {
                Id = entity.Id,
                ServiceId = entity.ServiceId,
                ServiceName = entity.ServiceName,
                OperationType = entity.OperationType,
                PackageFileName = entity.PackageFileName,
                PackageSizeBytes = entity.PackageSizeBytes,
                PackageSha256 = entity.PackageSha256,
                TargetVersion = entity.TargetVersion,
                BackupPath = entity.BackupPath,
                Status = entity.Status,
                SkippedFileCount = skippedFiles.Count,
                ErrorMessage = entity.ErrorMessage,
                AutoRolledBack = entity.AutoRolledBack,
                StartedAt = entity.StartedAt,
                FinishedAt = entity.FinishedAt,
                DurationMs = entity.DurationMs,
                OperatorName = entity.OperatorName
            };
        }

        private static ServiceUpgradeLogDetailDto MapToDetailDto(ServiceUpgradeLogEntity entity)
        {
            var steps = DeserializeSteps(entity.StepsLogJson);
            var skippedFiles = DeserializeSkippedFiles(entity.SkippedFilesJson);

            return new ServiceUpgradeLogDetailDto
            {
                Id = entity.Id,
                ServiceId = entity.ServiceId,
                ServiceName = entity.ServiceName,
                OperationType = entity.OperationType,
                PackageFileName = entity.PackageFileName,
                PackageSizeBytes = entity.PackageSizeBytes,
                PackageSha256 = entity.PackageSha256,
                TargetVersion = entity.TargetVersion,
                BackupPath = entity.BackupPath,
                Status = entity.Status,
                SkippedFileCount = skippedFiles.Count,
                ErrorMessage = entity.ErrorMessage,
                AutoRolledBack = entity.AutoRolledBack,
                StartedAt = entity.StartedAt,
                FinishedAt = entity.FinishedAt,
                DurationMs = entity.DurationMs,
                OperatorName = entity.OperatorName,
                Steps = MapStepsToDto(steps),
                SkippedFiles = skippedFiles.Select(f => new SkippedPreserveFileDto
                {
                    RelativePath = f.RelativePath,
                    Action = f.Action,
                    NewFileRelativePath = f.NewFileRelativePath
                }).ToList()
            };
        }

        private static List<UpgradeStepDto> MapStepsToDto(List<UpgradeStepRecord> steps)
        {
            var now = DateTime.Now;
            return steps.Select(s => new UpgradeStepDto
            {
                StepName = s.StepName,
                Stage = s.Stage,
                StartedAt = s.StartedAt,
                FinishedAt = s.FinishedAt,
                DurationMs = s.FinishedAt.HasValue
                    ? Math.Max(0L, (long)(s.FinishedAt.Value - s.StartedAt).TotalMilliseconds)
                    : Math.Max(0L, (long)(now - s.StartedAt).TotalMilliseconds),
                IsCompleted = s.FinishedAt.HasValue,
                IsSuccess = s.IsSuccess,
                Message = s.Message
            }).ToList();
        }

        private static int ResolveCurrentStageIndex(UpgradeStatusEnum status, List<UpgradeStepRecord> steps)
        {
            return status switch
            {
                UpgradeStatusEnum.Pending => 0,
                UpgradeStatusEnum.Stopping => 1,
                UpgradeStatusEnum.BackingUp => 2,
                UpgradeStatusEnum.Deploying => 3,
                UpgradeStatusEnum.Starting => 4,
                UpgradeStatusEnum.HealthChecking => 5,
                UpgradeStatusEnum.Succeeded => 5,
                _ => ResolveLastReachedStageIndex(steps)
            };
        }

        private static int ResolveLastReachedStageIndex(List<UpgradeStepRecord> steps)
        {
            var maxIdx = 0;
            foreach (var step in steps)
            {
                var idx = step.Stage switch
                {
                    nameof(UpgradeStatusEnum.Pending) => 0,
                    nameof(UpgradeStatusEnum.Stopping) => 1,
                    nameof(UpgradeStatusEnum.BackingUp) => 2,
                    nameof(UpgradeStatusEnum.Deploying) => 3,
                    nameof(UpgradeStatusEnum.Starting) => 4,
                    nameof(UpgradeStatusEnum.HealthChecking) => 5,
                    _ => -1
                };
                if (idx > maxIdx)
                {
                    maxIdx = idx;
                }
            }

            return maxIdx;
        }

        private async Task InsertUpgradeLogInShortUowAsync(ServiceUpgradeLogEntity log)
        {
            if (_unitOfWorkManager == null)
            {
                await _upgradeLogRepository.InsertAsync(log);
                return;
            }

            using var uow = _unitOfWorkManager.Begin(
                new AbpUnitOfWorkOptions { IsTransactional = false },
                requiresNew: true);
            await _upgradeLogRepository.InsertAsync(log);
            await uow.CompleteAsync(CancellationToken.None);
        }

        private async Task TryMarkLogFailedInShortUowAsync(Guid logId, string errorMessage, Guid? operatorId)
        {
            try
            {
                var now = DateTime.Now;
                async Task UpdateAsync()
                {
                    var db = await _upgradeLogRepository.GetDbContextAsync();
                    await db.Updateable<ServiceUpgradeLogEntity>()
                        .SetColumns(x => x.Status == UpgradeStatusEnum.Failed)
                        .SetColumns(x => x.ErrorMessage == errorMessage)
                        .SetColumns(x => x.FinishedAt == now)
                        .SetColumns(x => x.LastModificationTime == now)
                        .SetColumns(x => x.LastModifierId == operatorId)
                        .Where(x => x.Id == logId)
                        .ExecuteCommandAsync();
                }

                if (_unitOfWorkManager == null)
                {
                    await UpdateAsync();
                    return;
                }

                using var uow = _unitOfWorkManager.Begin(
                    new AbpUnitOfWorkOptions { IsTransactional = false },
                    requiresNew: true);
                await UpdateAsync();
                await uow.CompleteAsync(CancellationToken.None);
            }
            catch
            {
                // 保留原始入队异常
            }
        }

        private sealed class SimpleFallbackGuidGenerator : IGuidGenerator
        {
            public static readonly SimpleFallbackGuidGenerator Instance = new();

            public Guid Create() => Guid.NewGuid();
        }

        private static List<UpgradeStepRecord> DeserializeSteps(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<UpgradeStepRecord>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<UpgradeStepRecord>>(json, ReadJsonOptions)
                       ?? new List<UpgradeStepRecord>();
            }
            catch
            {
                return new List<UpgradeStepRecord>();
            }
        }

        private static List<SkippedPreserveFileRecord> DeserializeSkippedFiles(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<SkippedPreserveFileRecord>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<SkippedPreserveFileRecord>>(json, ReadJsonOptions)
                       ?? new List<SkippedPreserveFileRecord>();
            }
            catch
            {
                return new List<SkippedPreserveFileRecord>();
            }
        }

        internal static string SanitizeZipFileName(string rawFileName)
        {
            var stem = Path.GetFileNameWithoutExtension(rawFileName);
            var sb = new StringBuilder(stem.Length);
            foreach (var ch in stem)
            {
                if (char.IsLetterOrDigit(ch) || ch is '.' or '_' or '-')
                {
                    sb.Append(ch);
                }
                else
                {
                    sb.Append('_');
                }
            }

            var cleanedStem = sb.ToString().Trim('.', '_', '-', ' ');
            if (string.IsNullOrWhiteSpace(cleanedStem))
            {
                cleanedStem = "package";
            }

            if (cleanedStem.Length > 80)
            {
                cleanedStem = cleanedStem[..80].TrimEnd('.', ' ');
                if (string.IsNullOrWhiteSpace(cleanedStem))
                {
                    cleanedStem = "package";
                }
            }

            return cleanedStem + ".zip";
        }

        private static bool IsReparsePoint(string path)
            => FileSystemCleanupHelper.IsReparsePoint(path);

        private static void SafeDeleteFile(string path)
            => FileSystemCleanupHelper.SafeDeleteFile(path);
    }
}
