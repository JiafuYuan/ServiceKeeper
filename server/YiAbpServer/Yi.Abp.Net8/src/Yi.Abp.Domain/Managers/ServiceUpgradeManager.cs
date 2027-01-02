using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO.Compression;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Uow;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Abp.Domain.Shared.Options;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.Domain.Managers
{
    public class UpgradeExecutionRequest
    {
        public ManagedServiceEntity Service { get; set; } = null!;

        public string PackageZipPath { get; set; } = string.Empty;

        public string? OriginalPackageFileName { get; set; }

        public string? TargetVersion { get; set; }

        public bool StripTopLevelDirectory { get; set; }

        public bool? AutoRollbackOnFailOverride { get; set; }

        /// <summary>
        /// 仅增量覆盖（true 时不删除目标目录中原有的旧文件，仅覆盖/新增升级包内文件）
        /// </summary>
        public bool IncrementalOverlay { get; set; }

        public string? OperatorName { get; set; }

        public Guid? OperatorId { get; set; }

        /// <summary>
        /// 异步触发模式预创建的审计日志 ID（为空时由编排器自行新建）
        /// </summary>
        public Guid? ExistingLogId { get; set; }

        /// <summary>
        /// 调用方（如异步后台执行器）是否已持有服务级并发互斥锁（true 时由调用方负责释放）
        /// </summary>
        public bool LockAlreadyAcquired { get; set; }

        /// <summary>
        /// 异步触发时预写入的初始步骤列表
        /// </summary>
        public List<UpgradeStepRecord>? InitialSteps { get; set; }
    }

    public class RollbackExecutionRequest
    {
        public ManagedServiceEntity Service { get; set; } = null!;

        public string BackupId { get; set; } = string.Empty;

        public bool RestorePreservedFiles { get; set; }

        public string? OperatorName { get; set; }

        public Guid? OperatorId { get; set; }

        public Guid? ExistingLogId { get; set; }

        public bool LockAlreadyAcquired { get; set; }

        public List<UpgradeStepRecord>? InitialSteps { get; set; }
    }

    /// <summary>
    /// 托管服务安全升级与历史备份一键回滚核心编排引擎抽象
    /// </summary>
    public interface IServiceUpgradeManager
    {
        Task<ServiceUpgradeLogEntity> UpgradeAsync(
            UpgradeExecutionRequest request,
            CancellationToken cancellationToken = default);

        Task<ServiceUpgradeLogEntity> RollbackAsync(
            RollbackExecutionRequest request,
            CancellationToken cancellationToken = default);

        Task<ServiceUpgradeLogEntity> RollbackAsync(
            ManagedServiceEntity service,
            string backupId,
            bool restorePreservedFiles = false,
            string? operatorName = null,
            Guid? operatorId = null,
            CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// 托管服务安全升级与回滚编排引擎：
    /// - 同服务级并发互斥锁（ConcurrentDictionary&lt;Guid, SemaphoreSlim&gt;）
    /// - 固定 6 阶段状态机：Pending -> Stopping -> BackingUp -> Deploying -> Starting -> HealthChecking
    /// - 保留白名单差异部署（保护现网配置、另存 .new、不跟随 ReparsePoint/Junction、文件锁短暂重试）
    /// - 启动/健康观察失败时自动回滚至本次日期备份并恢复运行
    /// - 支持任意历史日期备份一键回滚（可选是否还原保留配置文件）
    /// </summary>
    public class ServiceUpgradeManager : IServiceUpgradeManager, ITransientDependency
    {
        public const int FileOperationMaxRetries = 3;
        public static readonly TimeSpan DefaultHealthCheckPollInterval = TimeSpan.FromSeconds(1);
        public static readonly TimeSpan DefaultFileRetryDelay = TimeSpan.FromMilliseconds(150);

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepository;
        private readonly ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> _upgradeLogRepository;
        private readonly INssmExecutor _nssmExecutor;
        private readonly IServiceProcessInspector _processInspector;
        private readonly IProcessGuard _processGuard;
        private readonly IPackageValidator _packageValidator;
        private readonly IServiceBackupManager _backupManager;
        private readonly IPreservePatternMatcher _preserveMatcher;
        private readonly IPathGuard _pathGuard;
        private readonly IReadOnlyList<IServiceUpgradeEventHandler> _eventHandlers;
        private readonly ServiceKeeperOptions _options;
        private readonly IGuidGenerator _guidGenerator;
        private readonly ILogger<ServiceUpgradeManager> _logger;
        private readonly IUnitOfWorkManager? _unitOfWorkManager;
        private readonly IServiceMonitorStore? _monitorStore;
        private readonly IServiceUpgradeLockRegistry _lockRegistry;
        private readonly IAppHealthProbe? _appHealthProbe;
        private readonly TimeSpan _healthCheckPollInterval;
        private readonly TimeSpan _fileRetryDelay;
        private readonly TimeSpan? _cleanupTimeoutOverride;

        [ActivatorUtilitiesConstructor]
        public ServiceUpgradeManager(
            ISqlSugarRepository<ManagedServiceEntity, Guid> serviceRepository,
            ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> upgradeLogRepository,
            INssmExecutor nssmExecutor,
            IServiceProcessInspector processInspector,
            IProcessGuard processGuard,
            IPackageValidator packageValidator,
            IServiceBackupManager backupManager,
            IPreservePatternMatcher preserveMatcher,
            IPathGuard pathGuard,
            IEnumerable<IServiceUpgradeEventHandler> eventHandlers,
            IOptions<ServiceKeeperOptions> options,
            IGuidGenerator guidGenerator,
            ILogger<ServiceUpgradeManager> logger,
            IUnitOfWorkManager unitOfWorkManager,
            IServiceMonitorStore monitorStore,
            IServiceUpgradeLockRegistry lockRegistry,
            IAppHealthProbe appHealthProbe)
            : this(
                serviceRepository,
                upgradeLogRepository,
                nssmExecutor,
                processInspector,
                processGuard,
                packageValidator,
                backupManager,
                preserveMatcher,
                pathGuard,
                eventHandlers,
                options.Value,
                guidGenerator,
                logger,
                null,
                null,
                unitOfWorkManager,
                monitorStore,
                null,
                lockRegistry,
                appHealthProbe)
        {
        }

        internal ServiceUpgradeManager(
            ISqlSugarRepository<ManagedServiceEntity, Guid> serviceRepository,
            ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> upgradeLogRepository,
            INssmExecutor nssmExecutor,
            IServiceProcessInspector processInspector,
            IProcessGuard processGuard,
            IPackageValidator packageValidator,
            IServiceBackupManager backupManager,
            IPreservePatternMatcher preserveMatcher,
            IPathGuard pathGuard,
            IEnumerable<IServiceUpgradeEventHandler> eventHandlers,
            ServiceKeeperOptions options,
            IGuidGenerator guidGenerator,
            ILogger<ServiceUpgradeManager> logger,
            TimeSpan? healthCheckPollInterval = null,
            TimeSpan? fileRetryDelay = null,
            IUnitOfWorkManager? unitOfWorkManager = null,
            IServiceMonitorStore? monitorStore = null,
            TimeSpan? cleanupTimeoutOverride = null,
            IServiceUpgradeLockRegistry? lockRegistry = null,
            IAppHealthProbe? appHealthProbe = null)
        {
            _serviceRepository = serviceRepository;
            _upgradeLogRepository = upgradeLogRepository;
            _nssmExecutor = nssmExecutor;
            _processInspector = processInspector;
            _processGuard = processGuard;
            _packageValidator = packageValidator;
            _backupManager = backupManager;
            _preserveMatcher = preserveMatcher;
            _pathGuard = pathGuard;
            _eventHandlers = eventHandlers?.ToList() ?? new List<IServiceUpgradeEventHandler>();
            _options = options;
            _guidGenerator = guidGenerator;
            _logger = logger;
            _unitOfWorkManager = unitOfWorkManager;
            _monitorStore = monitorStore;
            _lockRegistry = lockRegistry ?? new ServiceUpgradeLockRegistry();
            _appHealthProbe = appHealthProbe;
            _healthCheckPollInterval = healthCheckPollInterval.HasValue && healthCheckPollInterval.Value > TimeSpan.Zero
                ? healthCheckPollInterval.Value
                : DefaultHealthCheckPollInterval;
            _fileRetryDelay = fileRetryDelay.HasValue && fileRetryDelay.Value >= TimeSpan.Zero
                ? fileRetryDelay.Value
                : DefaultFileRetryDelay;
            _cleanupTimeoutOverride = cleanupTimeoutOverride.HasValue && cleanupTimeoutOverride.Value > TimeSpan.Zero
                ? cleanupTimeoutOverride.Value
                : null;
        }

        public async Task<ServiceUpgradeLogEntity> UpgradeAsync(
            UpgradeExecutionRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(request.Service);

            var service = request.Service;
            NssmExecutor.ValidateServiceName(service.ServiceName);
            var normalizedWorkDir = _pathGuard.ValidateRootDirectory(service.WorkDirectory);

            var ownsLock = !request.LockAlreadyAcquired;
            if (ownsLock && !_lockRegistry.TryAcquire(service.Id))
            {
                throw new UserFriendlyException(
                    $"服务 \"{service.ServiceName}\" 正在执行升级或回滚任务，请等待当前操作完成后再试。");
            }

            var sw = Stopwatch.StartNew();
            var hasExistingLog = request.ExistingLogId.HasValue;
            var logId = request.ExistingLogId ?? _guidGenerator.Create();
            var stagingDir = BuildStagingDirectory(logId.ToString("N"));
            var steps = request.InitialSteps != null
                ? new List<UpgradeStepRecord>(request.InitialSteps)
                : new List<UpgradeStepRecord>();
            var skippedFiles = new List<SkippedPreserveFileRecord>();

            var log = new ServiceUpgradeLogEntity(logId)
            {
                ServiceId = service.Id,
                ServiceName = service.ServiceName,
                OperationType = UpgradeOperationTypeEnum.Upgrade,
                PackageFileName = string.IsNullOrWhiteSpace(request.OriginalPackageFileName)
                    ? Path.GetFileName(request.PackageZipPath)
                    : request.OriginalPackageFileName.Trim(),
                TargetVersion = string.IsNullOrWhiteSpace(request.TargetVersion) ? null : request.TargetVersion.Trim(),
                Status = UpgradeStatusEnum.Pending,
                StepsLogJson = SerializeJson(steps),
                SkippedFilesJson = "[]",
                AutoRolledBack = false,
                StartedAt = DateTime.Now,
                OperatorName = request.OperatorName,
                CreatorId = request.OperatorId,
                CreationTime = DateTime.Now
            };

            ServiceBackupInfo? backupInfo = null;
            var hasModifiedLiveDir = false;
            var failedAtPending = false;
            var autoRollbackEnabled = request.AutoRollbackOnFailOverride ?? service.AutoRollbackOnFail;
            var isWebDirectory = service.DeployMode == ServiceDeployModeEnum.WebDirectory;
            int? livePid = null;
            var pipelineSucceeded = false;

            try
            {
                try
                {
                    if (!hasExistingLog)
                    {
                        await InsertLogInShortUowAsync(log);
                    }
                    else
                    {
                        await UpdateLogInShortUowAsync(log);
                    }

                    // 阶段 1：Pending - 校验升级包并解压至 staging
                    await RunStepAsync(log, steps, UpgradeStatusEnum.Pending, "校验升级包并解压", async () =>
                    {
                        var extractResult = await _packageValidator.ValidateAndExtractAsync(
                            request.PackageZipPath,
                            stagingDir,
                            request.StripTopLevelDirectory,
                            cancellationToken);

                        log.PackageSizeBytes = extractResult.SizeBytes;
                        log.PackageSha256 = extractResult.Sha256;
                        if (string.IsNullOrWhiteSpace(log.PackageFileName))
                        {
                            log.PackageFileName = extractResult.FileName;
                        }

                        var stripHint = extractResult.StripTopLevelApplied ? "（已自动剥离单层顶层目录）" : string.Empty;
                        return $"校验通过并解压 {extractResult.FileEntryCount} 个文件至暂存目录{stripHint}，SHA256={extractResult.Sha256[..12]}...";
                    }, onFailure: () => failedAtPending = true);

                    // 阶段 2：Stopping - Windows 服务模式需停服并确认文件锁释放；Web 目录发布模式自动跳过
                    if (!isWebDirectory)
                    {
                        await RunStepAsync(log, steps, UpgradeStatusEnum.Stopping, "停止服务并确认文件锁释放", async () =>
                        {
                            return await StopAndConfirmUnlockedAsync(service, cancellationToken);
                        });
                    }

                    // 阶段 3：BackingUp - 生成日期备份
                    await RunStepAsync(log, steps, UpgradeStatusEnum.BackingUp, "创建现网日期备份", async () =>
                    {
                        backupInfo = await _backupManager.CreateBackupAsync(service, cancellationToken);
                        log.BackupPath = backupInfo.RelativePath;
                        return $"备份已生成：{backupInfo.RelativePath}（{backupInfo.FileCount} 个文件，{backupInfo.ArchiveSizeBytes} 字节）";
                    });

                    // 阶段 4：Deploying - 按保留白名单部署新版本文件（支持镜像替换或仅增量覆盖）
                    var deployStepName = request.IncrementalOverlay
                        ? "按保留白名单增量覆盖目录文件"
                        : "按保留白名单部署新版本文件";
                    await RunStepAsync(log, steps, UpgradeStatusEnum.Deploying, deployStepName, async () =>
                    {
                        hasModifiedLiveDir = true;
                        var deploySummary = await DeployFromStagingAsync(
                            normalizedWorkDir,
                            stagingDir,
                            service.PreservePatternsJson,
                            preserveExistingFiles: true,
                            savePreservedAsNew: true,
                            skippedFiles,
                            cancellationToken,
                            cleanStaleFiles: !request.IncrementalOverlay);

                        log.SkippedFilesJson = SerializeJson(skippedFiles);
                        var modeNote = request.IncrementalOverlay ? "【增量覆盖模式】" : string.Empty;
                        return $"{modeNote}已清理旧文件 {deploySummary.DeletedFiles} 个、部署新文件 {deploySummary.CopiedFiles} 个、保留现网文件并另存 .new {deploySummary.PreservedSavedAsNew} 个、补建缺失保留文件 {deploySummary.CreatedMissingPreserved} 个。";
                    });

                    // 阶段 5 & 6：Starting / HealthChecking
                    if (!isWebDirectory)
                    {
                        await RunStepAsync(log, steps, UpgradeStatusEnum.Starting, "启动 Windows 服务", async () =>
                        {
                            var startResult = await _nssmExecutor.StartAsync(service.ServiceName, cancellationToken);
                            if (!startResult.IsSuccess)
                            {
                                var detail = !string.IsNullOrWhiteSpace(startResult.ErrorMessage)
                                    ? startResult.ErrorMessage
                                    : $"ExitCode={startResult.ExitCode}";
                                throw new InvalidOperationException($"启动服务失败：{detail}");
                            }

                            return "NSSM 启动命令执行成功。";
                        });

                        await RunStepAsync(log, steps, UpgradeStatusEnum.HealthChecking, "健康检查观察窗口", async () =>
                        {
                            var healthResult = await VerifyServiceHealthyAsync(service, cancellationToken);
                            livePid = healthResult.LivePid;
                            return healthResult.Message;
                        });
                    }
                    else if (service.HealthCheckType != HealthCheckTypeEnum.None)
                    {
                        await RunStepAsync(log, steps, UpgradeStatusEnum.HealthChecking, "应用级健康检查观察", async () =>
                        {
                            var healthResult = await VerifyServiceHealthyAsync(service, cancellationToken);
                            return healthResult.Message;
                        });
                    }

                    pipelineSucceeded = true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "托管服务升级失败：{ServiceName}，阶段：{Status}", service.ServiceName, log.Status);
                    log.ErrorMessage = ex.Message;

                    // 使用独立超时令牌隔离客户端断连/外部取消，确保自动回滚与失败日志完整闭环
                    using var cleanupCts = CreateCleanupCts(service);
                    var cleanupToken = cleanupCts.Token;

                    if (autoRollbackEnabled && backupInfo != null && hasModifiedLiveDir)
                    {
                        var autoRollbackResult = await TryExecuteAutoRollbackAsync(
                            service,
                            normalizedWorkDir,
                            backupInfo,
                            log,
                            steps,
                            cleanupToken);

                        sw.Stop();
                        var now = DateTime.Now;
                        log.FinishedAt = now;
                        log.DurationMs = sw.ElapsedMilliseconds;
                        log.StepsLogJson = SerializeJson(steps);
                        log.SkippedFilesJson = SerializeJson(skippedFiles);
                        log.LastModificationTime = now;
                        log.LastModifierId = request.OperatorId;

                        if (autoRollbackResult.IsSuccess)
                        {
                            log.Status = UpgradeStatusEnum.RolledBack;
                            log.AutoRolledBack = true;

                            try
                            {
                                await UpdateLogInShortUowAsync(log);
                            }
                            catch (Exception logEx)
                            {
                                _logger.LogError(
                                    logEx,
                                    "托管服务 {ServiceName} 自动回滚成功，但更新审计日志失败。",
                                    service.ServiceName);
                            }

                            try
                            {
                                var rollbackFinalStatus = isWebDirectory ? ServiceStatusEnum.Unknown : ServiceStatusEnum.Running;
                                await UpdateServiceMetadataAfterAutoRollbackAsync(
                                    service,
                                    rollbackFinalStatus,
                                    autoRollbackResult.LivePid,
                                    now,
                                    request.OperatorId);
                                if (!isWebDirectory)
                                {
                                    SyncMonitorStoreSnapshot(service, ServiceStatusEnum.Running, autoRollbackResult.LivePid, now);
                                }
                            }
                            catch (Exception metaEx)
                            {
                                _logger.LogError(
                                    metaEx,
                                    "托管服务 {ServiceName} 自动回滚成功，但回写服务状态失败。",
                                    service.ServiceName);
                            }

                            await NotifyEventAsync(
                                BuildEvent(log, service),
                                (handler, evt, ct) => handler.OnRollbackTriggeredAsync(evt, ct),
                                cleanupToken);

                            return log;
                        }
                    }

                    sw.Stop();
                    var failTime = DateTime.Now;
                    log.Status = UpgradeStatusEnum.Failed;
                    log.AutoRolledBack = false;
                    log.FinishedAt = failTime;
                    log.DurationMs = sw.ElapsedMilliseconds;
                    log.StepsLogJson = SerializeJson(steps);
                    log.SkippedFilesJson = SerializeJson(skippedFiles);
                    log.LastModificationTime = failTime;
                    log.LastModifierId = request.OperatorId;

                    try
                    {
                        await UpdateLogInShortUowAsync(log);
                    }
                    catch (Exception logEx)
                    {
                        _logger.LogError(
                            logEx,
                            "托管服务 {ServiceName} 升级失败后回写失败审计日志异常。",
                            service.ServiceName);
                    }

                    await RefreshServiceStatusAfterFailureAsync(service, request.OperatorId, cleanupToken);

                    await NotifyEventAsync(
                        BuildEvent(log, service),
                        (handler, evt, ct) => handler.OnUpgradeFailedAsync(evt, ct),
                        cleanupToken);

                    if (failedAtPending && ex is UserFriendlyException && !hasExistingLog)
                    {
                        throw;
                    }

                    return log;
                }

                // 架构隔离：6 阶段全部通过并完成健康观察后的最终元数据/日志收尾，
                // 彻底位于可触发自动回滚的 try/catch 之外——绝不允许因数据库收尾异常回滚健康新版本。
                if (pipelineSucceeded)
                {
                    sw.Stop();
                    var now = DateTime.Now;
                    log.Status = UpgradeStatusEnum.Succeeded;
                    log.FinishedAt = now;
                    log.DurationMs = sw.ElapsedMilliseconds;
                    log.StepsLogJson = SerializeJson(steps);
                    log.SkippedFilesJson = SerializeJson(skippedFiles);
                    log.LastModificationTime = now;
                    log.LastModifierId = request.OperatorId;

                    try
                    {
                        var finalStatus = isWebDirectory ? ServiceStatusEnum.Unknown : ServiceStatusEnum.Running;
                        await UpdateServiceMetadataAfterSuccessAsync(
                            service,
                            log.TargetVersion,
                            finalStatus,
                            livePid,
                            now,
                            request.OperatorId);
                        if (!isWebDirectory)
                        {
                            SyncMonitorStoreSnapshot(service, ServiceStatusEnum.Running, livePid, now);
                        }
                    }
                    catch (Exception metaEx)
                    {
                        _logger.LogError(
                            metaEx,
                            "托管服务 {ServiceName} 新版本已健康运行，但回写服务元数据失败（已隔离，不触发回滚）。",
                            service.ServiceName);
                    }

                    try
                    {
                        await UpdateLogInShortUowAsync(log);
                    }
                    catch (Exception logEx)
                    {
                        _logger.LogError(
                            logEx,
                            "托管服务 {ServiceName} 新版本已健康运行，但回写成功审计日志失败（已隔离，不触发回滚）。",
                            service.ServiceName);
                    }

                    using var notifyCts = CreateCleanupCts(service);
                    await NotifyEventAsync(
                        BuildEvent(log, service),
                        (handler, evt, ct) => handler.OnUpgradeCompletedAsync(evt, ct),
                        notifyCts.Token);
                }

                return log;
            }
            finally
            {
                SafeDeleteDirectory(stagingDir);
                if (ownsLock)
                {
                    _lockRegistry.Release(service.Id);
                }
            }
        }

        public Task<ServiceUpgradeLogEntity> RollbackAsync(
            ManagedServiceEntity service,
            string backupId,
            bool restorePreservedFiles = false,
            string? operatorName = null,
            Guid? operatorId = null,
            CancellationToken cancellationToken = default)
        {
            return RollbackAsync(new RollbackExecutionRequest
            {
                Service = service,
                BackupId = backupId,
                RestorePreservedFiles = restorePreservedFiles,
                OperatorName = operatorName,
                OperatorId = operatorId
            }, cancellationToken);
        }

        public async Task<ServiceUpgradeLogEntity> RollbackAsync(
            RollbackExecutionRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(request.Service);

            var service = request.Service;
            NssmExecutor.ValidateServiceName(service.ServiceName);
            var normalizedWorkDir = _pathGuard.ValidateRootDirectory(service.WorkDirectory);

            // 先行严格校验 backupId、路径边界与 backup.zip SHA256
            var verifiedBackup = await _backupManager.VerifyAndGetBackupArchiveAsync(
                service.ServiceName,
                request.BackupId,
                cancellationToken);

            var ownsLock = !request.LockAlreadyAcquired;
            if (ownsLock && !_lockRegistry.TryAcquire(service.Id))
            {
                throw new UserFriendlyException(
                    $"服务 \"{service.ServiceName}\" 正在执行升级或回滚任务，请等待当前操作完成后再试。");
            }

            var sw = Stopwatch.StartNew();
            var hasExistingLog = request.ExistingLogId.HasValue;
            var logId = request.ExistingLogId ?? _guidGenerator.Create();
            var stagingDir = BuildStagingDirectory(logId.ToString("N"));
            var steps = request.InitialSteps != null
                ? new List<UpgradeStepRecord>(request.InitialSteps)
                : new List<UpgradeStepRecord>();
            var skippedFiles = new List<SkippedPreserveFileRecord>();

            var log = new ServiceUpgradeLogEntity(logId)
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
                StepsLogJson = SerializeJson(steps),
                SkippedFilesJson = "[]",
                AutoRolledBack = false,
                StartedAt = DateTime.Now,
                OperatorName = request.OperatorName,
                CreatorId = request.OperatorId,
                CreationTime = DateTime.Now
            };

            var isWebDirectory = service.DeployMode == ServiceDeployModeEnum.WebDirectory;
            int? livePid = null;
            var pipelineSucceeded = false;

            try
            {
                try
                {
                    if (!hasExistingLog)
                    {
                        await InsertLogInShortUowAsync(log);
                    }
                    else
                    {
                        await UpdateLogInShortUowAsync(log);
                    }

                    // 1. 校验并安全解压历史备份包（支持 0 文件空目录备份）
                    await RunStepAsync(log, steps, UpgradeStatusEnum.Pending, "校验并解压历史备份包", async () =>
                    {
                        var (fileCount, isEmptyBackup) = await ExtractBackupToStagingAsync(
                            verifiedBackup,
                            stagingDir,
                            cancellationToken);

                        return isEmptyBackup
                            ? $"历史备份 \"{verifiedBackup.BackupId}\" 为空目录备份（0 个文件），SHA256 校验通过，将清理新增非保留文件。"
                            : $"历史备份 \"{verifiedBackup.BackupId}\" SHA256 校验通过并解压 {fileCount} 个文件。";
                    });

                    // 2. 停服并确认文件锁释放（仅 Windows 服务模式执行）
                    if (!isWebDirectory)
                    {
                        await RunStepAsync(log, steps, UpgradeStatusEnum.Stopping, "停止服务并确认文件锁释放", async () =>
                        {
                            return await StopAndConfirmUnlockedAsync(service, cancellationToken);
                        });
                    }

                    // 3. 部署还原历史备份文件
                    await RunStepAsync(log, steps, UpgradeStatusEnum.Deploying, "还原历史备份文件", async () =>
                    {
                        var deploySummary = await DeployFromStagingAsync(
                            normalizedWorkDir,
                            stagingDir,
                            service.PreservePatternsJson,
                            preserveExistingFiles: !request.RestorePreservedFiles,
                            savePreservedAsNew: false,
                            skippedFiles,
                            cancellationToken);

                        log.SkippedFilesJson = SerializeJson(skippedFiles);
                        var preserveNote = request.RestorePreservedFiles
                            ? "（已勾选同时还原保留配置文件）"
                            : $"（已跳过保护现网保留文件 {deploySummary.PreservedSkipped} 个）";
                        return $"已清理文件 {deploySummary.DeletedFiles} 个、还原文件 {deploySummary.CopiedFiles} 个{preserveNote}。";
                    });

                    // 4 & 5. 启动服务与健康观察
                    if (!isWebDirectory)
                    {
                        await RunStepAsync(log, steps, UpgradeStatusEnum.Starting, "启动 Windows 服务", async () =>
                        {
                            var startResult = await _nssmExecutor.StartAsync(service.ServiceName, cancellationToken);
                            if (!startResult.IsSuccess)
                            {
                                var detail = !string.IsNullOrWhiteSpace(startResult.ErrorMessage)
                                    ? startResult.ErrorMessage
                                    : $"ExitCode={startResult.ExitCode}";
                                throw new InvalidOperationException($"回滚后启动服务失败：{detail}");
                            }

                            return "NSSM 启动命令执行成功。";
                        });

                        await RunStepAsync(log, steps, UpgradeStatusEnum.HealthChecking, "回滚后健康检查观察", async () =>
                        {
                            var healthResult = await VerifyServiceHealthyAsync(service, cancellationToken);
                            livePid = healthResult.LivePid;
                            return healthResult.Message;
                        });
                    }
                    else if (service.HealthCheckType != HealthCheckTypeEnum.None)
                    {
                        await RunStepAsync(log, steps, UpgradeStatusEnum.HealthChecking, "回滚后应用级健康检查观察", async () =>
                        {
                            var healthResult = await VerifyServiceHealthyAsync(service, cancellationToken);
                            return healthResult.Message;
                        });
                    }

                    pipelineSucceeded = true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "托管服务一键回滚失败：{ServiceName}，备份：{BackupId}", service.ServiceName, request.BackupId);
                    sw.Stop();
                    var now = DateTime.Now;
                    log.Status = UpgradeStatusEnum.Failed;
                    log.ErrorMessage = ex.Message;
                    log.FinishedAt = now;
                    log.DurationMs = sw.ElapsedMilliseconds;
                    log.StepsLogJson = SerializeJson(steps);
                    log.SkippedFilesJson = SerializeJson(skippedFiles);
                    log.LastModificationTime = now;
                    log.LastModifierId = request.OperatorId;

                    try
                    {
                        await UpdateLogInShortUowAsync(log);
                    }
                    catch (Exception logEx)
                    {
                        _logger.LogError(logEx, "托管服务 {ServiceName} 回滚失败后回写审计日志异常。", service.ServiceName);
                    }

                    using var cleanupCts = CreateCleanupCts(service);
                    var cleanupToken = cleanupCts.Token;

                    await RefreshServiceStatusAfterFailureAsync(service, request.OperatorId, cleanupToken);

                    await NotifyEventAsync(
                        BuildEvent(log, service),
                        (handler, evt, ct) => handler.OnUpgradeFailedAsync(evt, ct),
                        cleanupToken);

                    return log;
                }

                if (pipelineSucceeded)
                {
                    sw.Stop();
                    var now = DateTime.Now;
                    log.Status = UpgradeStatusEnum.Succeeded;
                    log.FinishedAt = now;
                    log.DurationMs = sw.ElapsedMilliseconds;
                    log.StepsLogJson = SerializeJson(steps);
                    log.SkippedFilesJson = SerializeJson(skippedFiles);
                    log.LastModificationTime = now;
                    log.LastModifierId = request.OperatorId;

                    try
                    {
                        var finalStatus = isWebDirectory ? ServiceStatusEnum.Unknown : ServiceStatusEnum.Running;
                        await UpdateServiceMetadataAfterSuccessAsync(
                            service,
                            verifiedBackup.Manifest?.Version,
                            finalStatus,
                            livePid,
                            now,
                            request.OperatorId);
                        if (!isWebDirectory)
                        {
                            SyncMonitorStoreSnapshot(service, ServiceStatusEnum.Running, livePid, now);
                        }
                    }
                    catch (Exception metaEx)
                    {
                        _logger.LogError(
                            metaEx,
                            "托管服务 {ServiceName} 回滚已健康运行，但回写服务元数据失败（已隔离）。",
                            service.ServiceName);
                    }

                    try
                    {
                        await UpdateLogInShortUowAsync(log);
                    }
                    catch (Exception logEx)
                    {
                        _logger.LogError(
                            logEx,
                            "托管服务 {ServiceName} 回滚已健康运行，但回写审计日志失败（已隔离）。",
                            service.ServiceName);
                    }

                    using var notifyCts = CreateCleanupCts(service);
                    await NotifyEventAsync(
                        BuildEvent(log, service),
                        (handler, evt, ct) => handler.OnRollbackTriggeredAsync(evt, ct),
                        notifyCts.Token);
                }

                return log;
            }
            finally
            {
                SafeDeleteDirectory(stagingDir);
                if (ownsLock)
                {
                    _lockRegistry.Release(service.Id);
                }
            }
        }

        private async Task<(bool IsSuccess, int? LivePid, string? ErrorMessage)> TryExecuteAutoRollbackAsync(
            ManagedServiceEntity service,
            string normalizedWorkDir,
            ServiceBackupInfo backupInfo,
            ServiceUpgradeLogEntity log,
            List<UpgradeStepRecord> steps,
            CancellationToken cancellationToken)
        {
            var rollbackStaging = BuildStagingDirectory($"{log.Id:N}_autorollback");
            var rollbackSkipped = new List<SkippedPreserveFileRecord>();
            var isWebDirectory = service.DeployMode == ServiceDeployModeEnum.WebDirectory;
            int? livePid = null;
            try
            {
                await RunAutoRollbackSubStepAsync(steps, "AutoRollback:Extract", "自动回滚 - 校验并解压本次备份", async () =>
                {
                    var verified = await _backupManager.VerifyAndGetBackupArchiveAsync(
                        service.ServiceName,
                        backupInfo.BackupId,
                        cancellationToken);
                    var (fileCount, isEmptyBackup) = await ExtractBackupToStagingAsync(
                        verified,
                        rollbackStaging,
                        cancellationToken);
                    return isEmptyBackup
                        ? $"本次备份 \"{backupInfo.BackupId}\" 为空目录备份（0 个文件），SHA256 校验通过，将清理新增非保留文件。"
                        : $"已校验并解压本次备份 \"{backupInfo.BackupId}\"（{fileCount} 个文件）。";
                });

                if (!isWebDirectory)
                {
                    await RunAutoRollbackSubStepAsync(steps, "AutoRollback:Stop", "自动回滚 - 停服与解文件锁确认", async () =>
                    {
                        return await StopAndConfirmUnlockedAsync(service, cancellationToken);
                    });
                }

                await RunAutoRollbackSubStepAsync(steps, "AutoRollback:Deploy", "自动回滚 - 还原旧版本程序文件", async () =>
                {
                    var summary = await DeployFromStagingAsync(
                        normalizedWorkDir,
                        rollbackStaging,
                        service.PreservePatternsJson,
                        preserveExistingFiles: true,
                        savePreservedAsNew: false,
                        rollbackSkipped,
                        cancellationToken);
                    return $"已清理新增文件 {summary.DeletedFiles} 个、还原旧版本文件 {summary.CopiedFiles} 个，保护现网保留文件 {summary.PreservedSkipped} 个。";
                });

                if (!isWebDirectory)
                {
                    await RunAutoRollbackSubStepAsync(steps, "AutoRollback:Start", "自动回滚 - 重新启动服务", async () =>
                    {
                        var startResult = await _nssmExecutor.StartAsync(service.ServiceName, cancellationToken);
                        if (!startResult.IsSuccess)
                        {
                            throw new InvalidOperationException($"自动回滚启动服务失败：{startResult.ErrorMessage}");
                        }

                        return "自动回滚后服务已启动。";
                    });

                    await RunAutoRollbackSubStepAsync(steps, "AutoRollback:HealthCheck", "自动回滚 - 健康观察确认", async () =>
                    {
                        var health = await VerifyServiceHealthyAsync(service, cancellationToken);
                        livePid = health.LivePid;
                        return health.Message;
                    });
                }

                return (true, livePid, null);
            }
            catch (Exception rbEx)
            {
                _logger.LogError(rbEx, "托管服务自动回滚失败：{ServiceName}，备份：{BackupId}", service.ServiceName, backupInfo.BackupId);
                log.ErrorMessage = $"{log.ErrorMessage}；自动回滚失败：{rbEx.Message}";
                return (false, null, rbEx.Message);
            }
            finally
            {
                SafeDeleteDirectory(rollbackStaging);
            }
        }

        private async Task<(int FileCount, bool IsEmptyBackup)> ExtractBackupToStagingAsync(
            VerifiedBackupArchive verifiedBackup,
            string stagingDirectory,
            CancellationToken cancellationToken)
        {
            if (verifiedBackup.Manifest?.FileCount == 0 && IsVerifiedEmptyZipArchive(verifiedBackup.ArchiveFullPath))
            {
                Directory.CreateDirectory(stagingDirectory);
                return (0, true);
            }

            var extractResult = await _packageValidator.ValidateAndExtractAsync(
                verifiedBackup.ArchiveFullPath,
                stagingDirectory,
                stripTopLevelDirectory: false,
                cancellationToken);
            return (extractResult.FileEntryCount, false);
        }

        private static bool IsVerifiedEmptyZipArchive(string archiveFullPath)
        {
            try
            {
                using var archive = ZipFile.OpenRead(archiveFullPath);
                return archive.Entries.Count == 0;
            }
            catch (InvalidDataException)
            {
                throw new UserFriendlyException("历史备份归档不是有效的 ZIP 文件或已损坏，无法回滚。");
            }
        }

        private async Task<string> StopAndConfirmUnlockedAsync(
            ManagedServiceEntity service,
            CancellationToken cancellationToken)
        {
            // 升级 / 回滚停服阶段标记预期维护窗口，防止监控引擎误报为服务异常停止
            var transitionWindow = TimeSpan.FromSeconds(
                Math.Max(120, service.StopTimeoutSeconds + service.HealthCheckSeconds + 60));
            _monitorStore?.MarkExpectedTransition(service.Id, transitionWindow);

            var statusResult = await _nssmExecutor.GetStatusAsync(service.ServiceName, cancellationToken);
            var processSnapshot = _processInspector.Inspect(service.ServiceName);
            var previousPid = processSnapshot.Pid ?? service.LastPid;

            if (statusResult.Status is not (ServiceStatusEnum.Stopped or ServiceStatusEnum.NotInstalled))
            {
                var stopResult = await _nssmExecutor.StopAsync(service.ServiceName, cancellationToken);
                if (!stopResult.IsSuccess)
                {
                    var recheck = await _nssmExecutor.GetStatusAsync(service.ServiceName, cancellationToken);
                    if (recheck.Status is not (ServiceStatusEnum.Stopped or ServiceStatusEnum.NotInstalled))
                    {
                        var detail = !string.IsNullOrWhiteSpace(stopResult.ErrorMessage)
                            ? stopResult.ErrorMessage
                            : $"ExitCode={stopResult.ExitCode}";
                        throw new InvalidOperationException($"停止服务失败：{detail}");
                    }
                }
            }

            var timeout = TimeSpan.FromSeconds(Math.Max(1, service.StopTimeoutSeconds));
            var guardResult = await _processGuard.WaitForServiceStoppedAndUnlockedAsync(
                service,
                previousPid,
                timeout,
                cancellationToken);

            if (!guardResult.IsSuccess)
            {
                throw new InvalidOperationException(guardResult.FailureReason ?? guardResult.Message);
            }

            return guardResult.Message;
        }

        private async Task<DeploySummary> DeployFromStagingAsync(
            string normalizedWorkDir,
            string stagingDir,
            string? preservePatternsJson,
            bool preserveExistingFiles,
            bool savePreservedAsNew,
            List<SkippedPreserveFileRecord> skippedFiles,
            CancellationToken cancellationToken,
            bool cleanStaleFiles = true)
        {
            var patterns = _preserveMatcher.ParsePatterns(preservePatternsJson);
            var deletedFiles = 0;
            var copiedFiles = 0;
            var preservedSavedAsNew = 0;
            var preservedSkipped = 0;
            var createdMissingPreserved = 0;

            // 第一步：仅在镜像替换模式（cleanStaleFiles = true）下清理未命中保留白名单的旧文件与变空目录；增量覆盖模式不删除任何老文件
            if (cleanStaleFiles)
            {
                var existingFiles = new List<(string FullPath, string RelPath)>();
                var existingDirs = new List<(string FullPath, string RelPath, int Depth)>();
                CollectNonReparseEntries(normalizedWorkDir, existingFiles, existingDirs, cancellationToken);

                foreach (var (fullPath, relPath) in existingFiles)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var isPreserved = _preserveMatcher.IsMatch(relPath, patterns, isDirectory: false);
                    if (isPreserved && preserveExistingFiles)
                    {
                        continue;
                    }

                    await DeleteFileWithRetryAsync(fullPath, cancellationToken);
                    deletedFiles++;
                }

                // 自底向上清理已变空的非保留目录
                foreach (var (fullPath, relPath, _) in existingDirs.OrderByDescending(d => d.Depth))
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var isPreservedDir = _preserveMatcher.IsMatch(relPath, patterns, isDirectory: true);
                    if (isPreservedDir && preserveExistingFiles)
                    {
                        continue;
                    }

                    if (Directory.Exists(fullPath) && !IsReparsePoint(fullPath) && !HasAnyFileSystemEntry(fullPath))
                    {
                        await DeleteEmptyDirectoryWithRetryAsync(fullPath, cancellationToken);
                    }
                }
            }

            // 第二步：遍历 staging 新文件并按白名单策略部署
            var stagedFiles = new List<(string FullPath, string RelPath)>();
            var stagedDirs = new List<(string FullPath, string RelPath, int Depth)>();
            CollectNonReparseEntries(stagingDir, stagedFiles, stagedDirs, cancellationToken);

            foreach (var (stagedFullPath, relPath) in stagedFiles)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var targetResolved = _pathGuard.ResolveFilePath(normalizedWorkDir, relPath);
                var isPreserved = _preserveMatcher.IsMatch(relPath, patterns, isDirectory: false);

                if (isPreserved && preserveExistingFiles)
                {
                    if (File.Exists(targetResolved.FullPath))
                    {
                        if (savePreservedAsNew)
                        {
                            var newRelPath = $"{relPath}.new";
                            var newTargetResolved = _pathGuard.ResolveFilePath(normalizedWorkDir, newRelPath);
                            await CopyFileWithRetryAsync(stagedFullPath, newTargetResolved.FullPath, cancellationToken);
                            preservedSavedAsNew++;
                            skippedFiles.Add(new SkippedPreserveFileRecord
                            {
                                RelativePath = relPath,
                                Action = SkippedPreserveFileRecord.ActionPreservedAndSavedAsNew,
                                NewFileRelativePath = newRelPath
                            });
                        }
                        else
                        {
                            preservedSkipped++;
                            skippedFiles.Add(new SkippedPreserveFileRecord
                            {
                                RelativePath = relPath,
                                Action = SkippedPreserveFileRecord.ActionPreservedSkipped,
                                NewFileRelativePath = null
                            });
                        }
                    }
                    else
                    {
                        await CopyFileWithRetryAsync(stagedFullPath, targetResolved.FullPath, cancellationToken);
                        copiedFiles++;
                        createdMissingPreserved++;
                        skippedFiles.Add(new SkippedPreserveFileRecord
                        {
                            RelativePath = relPath,
                            Action = SkippedPreserveFileRecord.ActionCreatedMissingPreserved,
                            NewFileRelativePath = null
                        });
                    }
                }
                else
                {
                    await CopyFileWithRetryAsync(stagedFullPath, targetResolved.FullPath, cancellationToken);
                    copiedFiles++;
                }
            }

            return new DeploySummary(
                deletedFiles,
                copiedFiles,
                preservedSavedAsNew,
                preservedSkipped,
                createdMissingPreserved);
        }

        private async Task<(int? LivePid, string Message)> VerifyServiceHealthyAsync(
            ManagedServiceEntity service,
            CancellationToken cancellationToken)
        {
            var isWebDirectory = service.DeployMode == ServiceDeployModeEnum.WebDirectory;
            var appProbeEnabled = service.HealthCheckType != HealthCheckTypeEnum.None && _appHealthProbe != null;
            var window = TimeSpan.FromSeconds(Math.Max(0, service.HealthCheckSeconds));
            var sw = Stopwatch.StartNew();
            var pollCount = 0;
            int? latestPid = null;
            var anyAppProbeSucceeded = false;
            AppHealthProbeResult? lastAppProbe = null;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                pollCount++;

                if (!isWebDirectory)
                {
                    var statusResult = await _nssmExecutor.GetStatusAsync(service.ServiceName, cancellationToken);
                    if (statusResult.Status != ServiceStatusEnum.Running)
                    {
                        throw new InvalidOperationException(
                            $"健康检查失败（第 {pollCount} 次轮询，耗时 {sw.ElapsedMilliseconds}ms）：服务状态异常变为 {statusResult.Status}（{statusResult.Message}）。");
                    }

                    var snapshot = _processInspector.Inspect(service.ServiceName);
                    if (snapshot.IsFound)
                    {
                        if (snapshot.ScmStatus.HasValue && snapshot.ScmStatus.Value != ServiceStatusEnum.Running)
                        {
                            throw new InvalidOperationException(
                                $"健康检查失败（第 {pollCount} 次轮询）：Windows SCM 状态为 {snapshot.ScmStatus.Value}。");
                        }

                        if (snapshot.Pid is > 0)
                        {
                            if (!snapshot.IsProcessAlive)
                            {
                                throw new InvalidOperationException(
                                    $"健康检查失败（第 {pollCount} 次轮询）：服务进程 PID={snapshot.Pid} 已退出。");
                            }

                            latestPid = snapshot.Pid;
                        }
                    }
                }

                if (appProbeEnabled)
                {
                    lastAppProbe = await _appHealthProbe!.ProbeAsync(service, cancellationToken);
                    if (lastAppProbe.IsHealthy)
                    {
                        anyAppProbeSucceeded = true;
                        if (isWebDirectory)
                        {
                            sw.Stop();
                            return (
                                null,
                                $"Web 目录发布应用级健康检查通过（第 {pollCount} 次探活）：{lastAppProbe.Message}。");
                        }
                    }
                }

                if (sw.Elapsed >= window)
                {
                    sw.Stop();
                    if (appProbeEnabled && (!anyAppProbeSucceeded || lastAppProbe == null || !lastAppProbe.IsHealthy))
                    {
                        throw new InvalidOperationException(
                            $"应用级健康检查失败（观察窗口 {window.TotalSeconds:F0}s 结束，共探活 {pollCount} 次）：{lastAppProbe?.Message ?? "探活未通过"}。");
                    }

                    if (isWebDirectory)
                    {
                        return (
                            null,
                            $"Web 目录发布健康观察期（{window.TotalSeconds:F0}s）完成（共探活 {pollCount} 次）。");
                    }

                    var appHealthSuffix = appProbeEnabled && lastAppProbe != null
                        ? $"；应用级探活通过（{lastAppProbe.Message}）"
                        : string.Empty;

                    return (
                        latestPid,
                        $"健康观察期（{window.TotalSeconds:F0}s）通过，累计轮询 {pollCount} 次均保持 Running{(latestPid.HasValue ? $"（PID={latestPid}）" : string.Empty)}{appHealthSuffix}。");
                }

                var remaining = window - sw.Elapsed;
                var delay = remaining < _healthCheckPollInterval ? remaining : _healthCheckPollInterval;
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, cancellationToken);
                }
            }
        }

        private void CollectNonReparseEntries(
            string rootDirectory,
            List<(string FullPath, string RelPath)> files,
            List<(string FullPath, string RelPath, int Depth)> directories,
            CancellationToken cancellationToken)
        {
            var stack = new Stack<(string FullDir, string RelPrefix, int Depth)>();
            stack.Push((rootDirectory, string.Empty, 0));

            while (stack.Count > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var (currentDir, relPrefix, depth) = stack.Pop();
                var dirInfo = new DirectoryInfo(currentDir);

                IEnumerable<FileSystemInfo> entries;
                try
                {
                    entries = dirInfo.EnumerateFileSystemInfos();
                }
                catch (Exception ex) when (ex is UnauthorizedAccessException or DirectoryNotFoundException)
                {
                    _logger.LogWarning(ex, "遍历目录受限，已跳过：{Dir}", currentDir);
                    continue;
                }

                foreach (var entry in entries)
                {
                    cancellationToken.ThrowIfCancellationRequested();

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
                        _logger.LogWarning("部署阶段跳过 NTFS 符号链接/目录联接（防越界操作）：{Path}", entry.FullName);
                        continue;
                    }

                    var entryRel = string.IsNullOrEmpty(relPrefix)
                        ? entry.Name
                        : $"{relPrefix}/{entry.Name}";

                    if (entry is DirectoryInfo subDir)
                    {
                        directories.Add((subDir.FullName, entryRel, depth + 1));
                        stack.Push((subDir.FullName, entryRel, depth + 1));
                    }
                    else if (entry is FileInfo file)
                    {
                        files.Add((file.FullName, entryRel));
                    }
                }
            }
        }

        private async Task DeleteFileWithRetryAsync(string fullPath, CancellationToken cancellationToken)
        {
            for (var attempt = 1; attempt <= FileOperationMaxRetries; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    if (!File.Exists(fullPath))
                    {
                        return;
                    }

                    var attrs = File.GetAttributes(fullPath);
                    if ((attrs & FileAttributes.ReadOnly) != 0)
                    {
                        File.SetAttributes(fullPath, attrs & ~FileAttributes.ReadOnly);
                    }

                    File.Delete(fullPath);
                    return;
                }
                catch (Exception ex) when (attempt < FileOperationMaxRetries && (ex is IOException or UnauthorizedAccessException))
                {
                    if (_fileRetryDelay > TimeSpan.Zero)
                    {
                        await Task.Delay(_fileRetryDelay, cancellationToken);
                    }
                }
            }
        }

        private async Task DeleteEmptyDirectoryWithRetryAsync(string fullPath, CancellationToken cancellationToken)
        {
            for (var attempt = 1; attempt <= FileOperationMaxRetries; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    if (!Directory.Exists(fullPath) || HasAnyFileSystemEntry(fullPath))
                    {
                        return;
                    }

                    var attrs = File.GetAttributes(fullPath);
                    if ((attrs & FileAttributes.ReparsePoint) != 0)
                    {
                        return;
                    }

                    if ((attrs & FileAttributes.ReadOnly) != 0)
                    {
                        File.SetAttributes(fullPath, attrs & ~FileAttributes.ReadOnly);
                    }

                    Directory.Delete(fullPath, recursive: false);
                    return;
                }
                catch (Exception ex) when (attempt < FileOperationMaxRetries && (ex is IOException or UnauthorizedAccessException))
                {
                    if (_fileRetryDelay > TimeSpan.Zero)
                    {
                        await Task.Delay(_fileRetryDelay, cancellationToken);
                    }
                }
            }
        }

        private async Task CopyFileWithRetryAsync(string sourcePath, string targetPath, CancellationToken cancellationToken)
        {
            var parentDir = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrWhiteSpace(parentDir))
            {
                Directory.CreateDirectory(parentDir);
            }

            for (var attempt = 1; attempt <= FileOperationMaxRetries; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    if (File.Exists(targetPath))
                    {
                        var attrs = File.GetAttributes(targetPath);
                        if ((attrs & FileAttributes.ReadOnly) != 0)
                        {
                            File.SetAttributes(targetPath, attrs & ~FileAttributes.ReadOnly);
                        }
                    }

                    File.Copy(sourcePath, targetPath, overwrite: true);
                    return;
                }
                catch (Exception ex) when (attempt < FileOperationMaxRetries && (ex is IOException or UnauthorizedAccessException))
                {
                    if (_fileRetryDelay > TimeSpan.Zero)
                    {
                        await Task.Delay(_fileRetryDelay, cancellationToken);
                    }
                }
            }
        }

        private async Task RunStepAsync(
            ServiceUpgradeLogEntity log,
            List<UpgradeStepRecord> steps,
            UpgradeStatusEnum stage,
            string stepName,
            Func<Task<string>> action,
            Action? onFailure = null)
        {
            var record = new UpgradeStepRecord
            {
                StepName = stepName,
                Stage = stage.ToString(),
                StartedAt = DateTime.Now,
                FinishedAt = null,
                IsSuccess = false,
                Message = "执行中..."
            };

            // 阶段开始前即通过短非事务 UoW 落库 Status 与进行中步骤，确保前端 1s 轮询 /progress 实时可见当前步骤与健康观察倒计时
            steps.Add(record);
            log.Status = stage;
            log.StepsLogJson = SerializeJson(steps);
            await UpdateLogInShortUowAsync(log);

            try
            {
                record.Message = await action();
                record.IsSuccess = true;
                record.FinishedAt = DateTime.Now;
                log.StepsLogJson = SerializeJson(steps);
                await UpdateLogInShortUowAsync(log);
            }
            catch (Exception ex)
            {
                onFailure?.Invoke();
                record.IsSuccess = false;
                record.Message = ex.Message;
                record.FinishedAt = DateTime.Now;
                log.StepsLogJson = SerializeJson(steps);
                throw;
            }
        }

        private async Task ExecuteInShortUowAsync(Func<Task> action)
        {
            if (_unitOfWorkManager == null)
            {
                await action();
                return;
            }

            using var uow = _unitOfWorkManager.Begin(
                new AbpUnitOfWorkOptions { IsTransactional = false },
                requiresNew: true);
            await action();
            await uow.CompleteAsync(CancellationToken.None);
        }

        private Task InsertLogInShortUowAsync(ServiceUpgradeLogEntity log)
        {
            return ExecuteInShortUowAsync(async () =>
            {
                await _upgradeLogRepository.InsertAsync(log);
            });
        }

        private Task UpdateLogInShortUowAsync(ServiceUpgradeLogEntity log)
        {
            return ExecuteInShortUowAsync(async () =>
            {
                var db = await _upgradeLogRepository.GetDbContextAsync();
                await db.Updateable<ServiceUpgradeLogEntity>()
                    .SetColumns(x => x.PackageFileName == log.PackageFileName)
                    .SetColumns(x => x.PackageSizeBytes == log.PackageSizeBytes)
                    .SetColumns(x => x.PackageSha256 == log.PackageSha256)
                    .SetColumns(x => x.TargetVersion == log.TargetVersion)
                    .SetColumns(x => x.BackupPath == log.BackupPath)
                    .SetColumns(x => x.Status == log.Status)
                    .SetColumns(x => x.StepsLogJson == log.StepsLogJson)
                    .SetColumns(x => x.SkippedFilesJson == log.SkippedFilesJson)
                    .SetColumns(x => x.ErrorMessage == log.ErrorMessage)
                    .SetColumns(x => x.AutoRolledBack == log.AutoRolledBack)
                    .SetColumns(x => x.FinishedAt == log.FinishedAt)
                    .SetColumns(x => x.DurationMs == log.DurationMs)
                    .SetColumns(x => x.LastModificationTime == log.LastModificationTime)
                    .SetColumns(x => x.LastModifierId == log.LastModifierId)
                    .Where(x => x.Id == log.Id)
                    .ExecuteCommandAsync();
            });
        }

        private Task UpdateServiceMetadataAfterSuccessAsync(
            ManagedServiceEntity service,
            string? targetVersion,
            ServiceStatusEnum status,
            int? livePid,
            DateTime now,
            Guid? operatorId)
        {
            var hasNewVersion = !string.IsNullOrWhiteSpace(targetVersion);
            if (hasNewVersion)
            {
                service.CurrentVersion = targetVersion;
            }

            service.LastKnownStatus = status;
            service.LastStartTime = now;
            service.LastCheckTime = now;
            if (livePid.HasValue)
            {
                service.LastPid = livePid;
            }

            service.LastModificationTime = now;
            service.LastModifierId = operatorId;

            return ExecuteInShortUowAsync(async () =>
            {
                var db = await _serviceRepository.GetDbContextAsync();
                var updateable = db.Updateable<ManagedServiceEntity>()
                    .SetColumns(x => x.LastKnownStatus == status)
                    .SetColumns(x => x.LastStartTime == now)
                    .SetColumns(x => x.LastCheckTime == now)
                    .SetColumns(x => x.LastModificationTime == now)
                    .SetColumns(x => x.LastModifierId == operatorId);

                if (hasNewVersion)
                {
                    updateable = updateable.SetColumns(x => x.CurrentVersion == targetVersion);
                }

                if (livePid.HasValue)
                {
                    updateable = updateable.SetColumns(x => x.LastPid == livePid);
                }

                await updateable
                    .Where(x => x.Id == service.Id && !x.IsDeleted)
                    .ExecuteCommandAsync();
            });
        }

        private Task UpdateServiceMetadataAfterAutoRollbackAsync(
            ManagedServiceEntity service,
            ServiceStatusEnum status,
            int? livePid,
            DateTime now,
            Guid? operatorId)
        {
            service.LastKnownStatus = status;
            service.LastStartTime = now;
            service.LastCheckTime = now;
            if (livePid.HasValue)
            {
                service.LastPid = livePid;
            }

            service.LastModificationTime = now;
            service.LastModifierId = operatorId;

            return ExecuteInShortUowAsync(async () =>
            {
                var db = await _serviceRepository.GetDbContextAsync();
                var updateable = db.Updateable<ManagedServiceEntity>()
                    .SetColumns(x => x.LastKnownStatus == status)
                    .SetColumns(x => x.LastStartTime == now)
                    .SetColumns(x => x.LastCheckTime == now)
                    .SetColumns(x => x.LastModificationTime == now)
                    .SetColumns(x => x.LastModifierId == operatorId);

                if (livePid.HasValue)
                {
                    updateable = updateable.SetColumns(x => x.LastPid == livePid);
                }

                await updateable
                    .Where(x => x.Id == service.Id && !x.IsDeleted)
                    .ExecuteCommandAsync();
            });
        }

        private CancellationTokenSource CreateCleanupCts(ManagedServiceEntity service)
        {
            var timeout = _cleanupTimeoutOverride
                ?? TimeSpan.FromSeconds(Math.Max(30, service.StopTimeoutSeconds + service.HealthCheckSeconds + 30));
            return new CancellationTokenSource(timeout);
        }

        private void SyncMonitorStoreSnapshot(
            ManagedServiceEntity service,
            ServiceStatusEnum status,
            int? livePid,
            DateTime now,
            string? lastError = null)
        {
            if (_monitorStore == null)
            {
                return;
            }

            try
            {
                var existing = _monitorStore.GetSnapshot(service.Id);
                var previousStatus = existing?.Status;
                var statusChanged = previousStatus.HasValue && previousStatus.Value != status;
                var effectivePid = status == ServiceStatusEnum.Running
                    ? (livePid ?? existing?.Pid)
                    : null;

                _monitorStore.UpsertSnapshot(new ServiceMonitorSnapshot
                {
                    ServiceId = service.Id,
                    ServiceName = service.ServiceName,
                    DisplayName = existing?.DisplayName ?? service.DisplayName,
                    DeployMode = service.DeployMode,
                    MonitorEnabled = existing?.MonitorEnabled ?? service.MonitorEnabled,
                    Status = status,
                    PreviousStatus = statusChanged ? previousStatus : existing?.PreviousStatus,
                    Pid = effectivePid,
                    IsProcessAlive = status == ServiceStatusEnum.Running && effectivePid.HasValue,
                    WorkingSetMb = existing?.WorkingSetMb,
                    ProcessStartTime = status == ServiceStatusEnum.Running ? now : existing?.ProcessStartTime,
                    LastCheckTime = now,
                    LastStatusChangedTime = statusChanged ? now : existing?.LastStatusChangedTime,
                    LastError = lastError,
                    MonitorHeartbeatTime = existing?.MonitorHeartbeatTime,
                    HealthCheckType = service.HealthCheckType,
                    AppHealthStatus = existing?.AppHealthStatus ?? AppHealthProbeConsts.StatusNotConfigured,
                    AppHealthLatencyMs = existing?.AppHealthLatencyMs,
                    AppHealthMessage = existing?.AppHealthMessage,
                    AppHealthCheckedAt = existing?.AppHealthCheckedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "同步托管服务 {ServiceName} 监控快照失败（已忽略）。", service.ServiceName);
            }
        }

        private static async Task RunAutoRollbackSubStepAsync(
            List<UpgradeStepRecord> steps,
            string stage,
            string stepName,
            Func<Task<string>> action)
        {
            var record = new UpgradeStepRecord
            {
                StepName = stepName,
                Stage = stage,
                StartedAt = DateTime.Now
            };

            try
            {
                record.Message = await action();
                record.IsSuccess = true;
                record.FinishedAt = DateTime.Now;
                steps.Add(record);
            }
            catch (Exception ex)
            {
                record.IsSuccess = false;
                record.Message = ex.Message;
                record.FinishedAt = DateTime.Now;
                steps.Add(record);
                throw;
            }
        }

        private async Task RefreshServiceStatusAfterFailureAsync(
            ManagedServiceEntity service,
            Guid? operatorId,
            CancellationToken cancellationToken)
        {
            if (service.DeployMode == ServiceDeployModeEnum.WebDirectory)
            {
                service.LastKnownStatus = ServiceStatusEnum.Unknown;
                service.LastPid = null;
                return;
            }

            try
            {
                var status = await _nssmExecutor.GetStatusAsync(service.ServiceName, cancellationToken);
                var now = DateTime.Now;
                int? livePid = null;
                try
                {
                    var snap = _processInspector.Inspect(service.ServiceName);
                    if (status.Status == ServiceStatusEnum.Running &&
                        snap.IsFound &&
                        snap.Pid is > 0 &&
                        snap.IsProcessAlive)
                    {
                        livePid = snap.Pid;
                    }
                }
                catch
                {
                }

                var effectivePid = status.Status == ServiceStatusEnum.Running
                    ? (livePid ?? service.LastPid)
                    : null;

                service.LastKnownStatus = status.Status;
                service.LastPid = effectivePid;
                service.LastCheckTime = now;
                service.LastModificationTime = now;
                service.LastModifierId = operatorId;

                await ExecuteInShortUowAsync(async () =>
                {
                    var db = await _serviceRepository.GetDbContextAsync();
                    await db.Updateable<ManagedServiceEntity>()
                        .SetColumns(x => x.LastKnownStatus == status.Status)
                        .SetColumns(x => x.LastPid == effectivePid)
                        .SetColumns(x => x.LastCheckTime == now)
                        .SetColumns(x => x.LastModificationTime == now)
                        .SetColumns(x => x.LastModifierId == operatorId)
                        .Where(x => x.Id == service.Id && !x.IsDeleted)
                        .ExecuteCommandAsync();
                });

                SyncMonitorStoreSnapshot(service, status.Status, effectivePid, now);
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "升级/回滚失败后刷新服务状态失败：{ServiceName}", service.ServiceName);
            }
        }

        private async Task NotifyEventAsync(
            ServiceUpgradeEvent upgradeEvent,
            Func<IServiceUpgradeEventHandler, ServiceUpgradeEvent, CancellationToken, Task> invoker,
            CancellationToken cancellationToken)
        {
            foreach (var handler in _eventHandlers)
            {
                try
                {
                    await invoker(handler, upgradeEvent, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "升级事件处理器 {HandlerType} 执行异常（已隔离，不影响主流程）。",
                        handler.GetType().Name);
                }
            }
        }

        private static ServiceUpgradeEvent BuildEvent(ServiceUpgradeLogEntity log, ManagedServiceEntity service)
        {
            return new ServiceUpgradeEvent
            {
                UpgradeLogId = log.Id,
                ServiceId = service.Id,
                ServiceName = service.ServiceName,
                DisplayName = service.DisplayName,
                OperationType = log.OperationType,
                Status = log.Status,
                TargetVersion = log.TargetVersion,
                BackupPath = log.BackupPath,
                AutoRolledBack = log.AutoRolledBack,
                ErrorMessage = log.ErrorMessage,
                OperatorName = log.OperatorName,
                DurationMs = log.DurationMs,
                Timestamp = DateTime.Now
            };
        }

        private string BuildStagingDirectory(string token)
        {
            var packagesRoot = Path.TrimEndingDirectorySeparator(_options.ResolvePackagesRootDir());
            return Path.GetFullPath(Path.Combine(packagesRoot, "staging", token));
        }

        private static bool HasAnyFileSystemEntry(string directoryPath)
        {
            try
            {
                return Directory.EnumerateFileSystemEntries(directoryPath).Any();
            }
            catch
            {
                return true;
            }
        }

        private static bool IsReparsePoint(string path)
            => FileSystemCleanupHelper.IsReparsePoint(path);

        private static string SerializeJson<T>(T value)
            => JsonSerializer.Serialize(value, JsonOptions);

        private static void SafeDeleteDirectory(string path)
            => FileSystemCleanupHelper.SafeDeleteDirectory(path);

        private sealed record DeploySummary(
            int DeletedFiles,
            int CopiedFiles,
            int PreservedSavedAsNew,
            int PreservedSkipped,
            int CreatedMissingPreserved);
    }
}
