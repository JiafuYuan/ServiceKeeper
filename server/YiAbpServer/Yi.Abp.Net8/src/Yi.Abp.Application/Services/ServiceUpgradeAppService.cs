using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SqlSugar;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Users;
using Yi.Abp.Application.Contracts.Dtos.Keeper;
using Yi.Abp.Application.Contracts.IServices;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Consts;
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

        private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepository;
        private readonly ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> _upgradeLogRepository;
        private readonly IPackageValidator _packageValidator;
        private readonly IServiceBackupManager _backupManager;
        private readonly IServiceUpgradeManager _upgradeManager;
        private readonly IPathGuard _pathGuard;
        private readonly ICurrentUser _currentUser;
        private readonly ServiceKeeperOptions _options;

        public ServiceUpgradeAppService(
            ISqlSugarRepository<ManagedServiceEntity, Guid> serviceRepository,
            ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> upgradeLogRepository,
            IPackageValidator packageValidator,
            IServiceBackupManager backupManager,
            IServiceUpgradeManager upgradeManager,
            IPathGuard pathGuard,
            ICurrentUser currentUser,
            IOptions<ServiceKeeperOptions> options)
        {
            _serviceRepository = serviceRepository;
            _upgradeLogRepository = upgradeLogRepository;
            _packageValidator = packageValidator;
            _backupManager = backupManager;
            _upgradeManager = upgradeManager;
            _pathGuard = pathGuard;
            _currentUser = currentUser;
            _options = options.Value;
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
        public async Task<ServiceUpgradeLogDetailDto> ExecuteAsync(
            [FromRoute] Guid serviceId,
            [FromBody] ExecuteUpgradeInput input)
        {
            if (input == null)
            {
                throw new UserFriendlyException("升级请求参数不能为空。");
            }

            NssmExecutor.ValidateNoControlChars(input.TargetVersion, "目标版本号");

            var service = await GetRequiredServiceAsync(serviceId);
            var (resolvedPackagePath, displayFileName) = ResolveControlledPackagePath(serviceId, input);

            var log = await _upgradeManager.UpgradeAsync(new UpgradeExecutionRequest
            {
                Service = service,
                PackageZipPath = resolvedPackagePath,
                OriginalPackageFileName = displayFileName,
                TargetVersion = input.TargetVersion,
                StripTopLevelDirectory = input.StripTopLevelDirectory,
                AutoRollbackOnFailOverride = input.AutoRollbackOnFail,
                OperatorName = ResolveOperatorName(),
                OperatorId = _currentUser.Id
            });

            return MapToDetailDto(log);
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
        public async Task<ServiceUpgradeLogDetailDto> RollbackAsync(
            [FromRoute] Guid serviceId,
            [FromBody] ExecuteRollbackInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.BackupId))
            {
                throw new UserFriendlyException("请指定要回滚的历史备份标识 BackupId。");
            }

            var service = await GetRequiredServiceAsync(serviceId);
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

        private (string FullPath, string DisplayFileName) ResolveControlledPackagePath(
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

                return (matchedPath, displayFileName);
            }

            if (!string.IsNullOrWhiteSpace(input.PackageRelativePath))
            {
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

                return (resolved.FullPath, Path.GetFileName(resolved.FullPath));
            }

            throw new UserFriendlyException("请先上传升级包（提供 PackageToken）后再执行升级。");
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
                Steps = steps.Select(s => new UpgradeStepDto
                {
                    StepName = s.StepName,
                    Stage = s.Stage,
                    StartedAt = s.StartedAt,
                    FinishedAt = s.FinishedAt,
                    DurationMs = Math.Max(0L, (long)(s.FinishedAt - s.StartedAt).TotalMilliseconds),
                    IsSuccess = s.IsSuccess,
                    Message = s.Message
                }).ToList(),
                SkippedFiles = skippedFiles.Select(f => new SkippedPreserveFileDto
                {
                    RelativePath = f.RelativePath,
                    Action = f.Action,
                    NewFileRelativePath = f.NewFileRelativePath
                }).ToList()
            };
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
        {
            try
            {
                return (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;
            }
            catch
            {
                return false;
            }
        }

        private static void SafeDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
            }
        }
    }
}
