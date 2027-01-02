using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Yi.Abp.Application.Contracts.Dtos.Keeper;
using Yi.Abp.Application.Contracts.IServices;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Consts;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Framework.Rbac.Domain.Authorization;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.Application.Services
{
    /// <summary>
    /// ServiceKeeper 托管服务配置文件在线管理应用服务
    /// </summary>
    [Authorize]
    [Route("api/app/service-config")]
    public class ServiceConfigAppService : ApplicationService, IServiceConfigAppService
    {
        private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepository;
        private readonly IServiceConfigManager _configManager;
        private readonly IServiceMonitorStore _monitorStore;

        public ServiceConfigAppService(
            ISqlSugarRepository<ManagedServiceEntity, Guid> serviceRepository,
            IServiceConfigManager configManager,
            IServiceMonitorStore monitorStore)
        {
            _serviceRepository = serviceRepository;
            _configManager = configManager;
            _monitorStore = monitorStore;
        }

        private static readonly HashSet<string> ExecutableExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".exe", ".bat", ".cmd", ".com", ".ps1"
        };

        [HttpGet("host-fs")]
        [Permission(ServiceKeeperPermissions.ServiceList)]
        public Task<HostFsListDto> BrowseHostFsAsync(
            [FromQuery] string? path = null,
            [FromQuery] string? mode = null)
        {
            const int maxEntries = 500;
            var dirOnly = string.Equals(mode, "directory", StringComparison.OrdinalIgnoreCase);

            // 空路径返回主机磁盘驱动器列表
            if (string.IsNullOrWhiteSpace(path))
            {
                var driveItems = new List<HostFsEntryDto>();
                foreach (var drive in DriveInfo.GetDrives())
                {
                    try
                    {
                        if (!drive.IsReady)
                        {
                            continue;
                        }

                        var label = string.IsNullOrWhiteSpace(drive.VolumeLabel)
                            ? drive.DriveType.ToString()
                            : drive.VolumeLabel;
                        var freeGb = (drive.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0)).ToString("F1");
                        var totalGb = (drive.TotalSize / (1024.0 * 1024.0 * 1024.0)).ToString("F1");

                        driveItems.Add(new HostFsEntryDto
                        {
                            Name = drive.Name.TrimEnd('\\'),
                            FullPath = drive.RootDirectory.FullName,
                            IsDirectory = true,
                            IsDrive = true,
                            IsExecutable = false,
                            SizeBytes = drive.TotalSize,
                            Description = $"{label}（可用 {freeGb} GB / 共 {totalGb} GB）"
                        });
                    }
                    catch
                    {
                        // 忽略不可访问的光驱或脱机盘符
                    }
                }

                return Task.FromResult(new HostFsListDto
                {
                    CurrentPath = string.Empty,
                    ParentPath = null,
                    IsDriveList = true,
                    IsTruncated = false,
                    MaxEntries = maxEntries,
                    Items = driveItems
                });
            }

            var fullPath = NssmExecutor.ValidateWorkDirectory(path);
            if (!Directory.Exists(fullPath))
            {
                throw new UserFriendlyException($"目录不存在：{fullPath}");
            }

            var dirInfo = new DirectoryInfo(fullPath);
            var parentPath = dirInfo.Parent?.FullName;

            var subDirs = new List<DirectoryInfo>();
            var files = new List<FileInfo>();

            try
            {
                foreach (var entry in dirInfo.EnumerateFileSystemInfos())
                {
                    try
                    {
                        if ((entry.Attributes & FileAttributes.System) != 0)
                        {
                            continue;
                        }

                        if (entry is DirectoryInfo subDir)
                        {
                            subDirs.Add(subDir);
                        }
                        else if (!dirOnly && entry is FileInfo file)
                        {
                            files.Add(file);
                        }
                    }
                    catch
                    {
                        // 忽略单个无权限条目
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new UserFriendlyException($"无权读取目录内容：{ex.Message}");
            }

            subDirs.Sort((a, b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));
            files.Sort((a, b) =>
            {
                var aExec = ExecutableExtensions.Contains(a.Extension);
                var bExec = ExecutableExtensions.Contains(b.Extension);
                if (aExec != bExec)
                {
                    return aExec ? -1 : 1;
                }

                return StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name);
            });

            var totalFound = subDirs.Count + files.Count;
            var isTruncated = totalFound > maxEntries;
            var items = new List<HostFsEntryDto>(Math.Min(totalFound, maxEntries));

            foreach (var subDir in subDirs)
            {
                if (items.Count >= maxEntries)
                {
                    break;
                }

                items.Add(new HostFsEntryDto
                {
                    Name = subDir.Name,
                    FullPath = subDir.FullName,
                    IsDirectory = true,
                    IsDrive = false,
                    IsExecutable = false,
                    SizeBytes = 0,
                    LastModifiedTime = subDir.LastWriteTime
                });
            }

            foreach (var file in files)
            {
                if (items.Count >= maxEntries)
                {
                    break;
                }

                long sizeBytes = 0;
                DateTime? lastWrite = null;
                try
                {
                    sizeBytes = file.Length;
                    lastWrite = file.LastWriteTime;
                }
                catch
                {
                    // 忽略瞬时元数据异常
                }

                items.Add(new HostFsEntryDto
                {
                    Name = file.Name,
                    FullPath = file.FullName,
                    IsDirectory = false,
                    IsDrive = false,
                    IsExecutable = ExecutableExtensions.Contains(file.Extension),
                    SizeBytes = sizeBytes,
                    LastModifiedTime = lastWrite
                });
            }

            return Task.FromResult(new HostFsListDto
            {
                CurrentPath = fullPath,
                ParentPath = parentPath,
                IsDriveList = false,
                IsTruncated = isTruncated,
                MaxEntries = maxEntries,
                Items = items
            });
        }

        [HttpGet("browse-directory")]
        [Permission(ServiceKeeperPermissions.ServiceList)]
        public async Task<ConfigDirectoryEntriesDto> BrowseDirectoryAsync(
            [FromQuery] string workDirectory,
            [FromQuery] string? subPath = null)
        {
            var fullWorkDir = NssmExecutor.ValidateWorkDirectory(workDirectory);
            var result = await _configManager.ListEntriesAsync(
                fullWorkDir,
                preservePatternsJson: "[]",
                subPath);

            return new ConfigDirectoryEntriesDto
            {
                ServiceId = Guid.Empty,
                ServiceName = string.Empty,
                WorkDirectory = result.WorkDirectory,
                CurrentSubPath = result.CurrentSubPath,
                IsTruncated = result.IsTruncated,
                MaxEntries = result.MaxEntries,
                Items = result.Items.Select(item => new ConfigEntryDto
                {
                    RelativePath = item.RelativePath,
                    Name = item.Name,
                    IsDirectory = item.IsDirectory,
                    SizeBytes = item.SizeBytes,
                    LastModifiedTime = item.LastModifiedTime,
                    IsPreserved = item.IsPreserved,
                    IsBackupFile = item.IsBackupFile,
                    IsEditable = item.IsEditable
                }).ToList()
            };
        }

        [HttpGet("{serviceId:guid}/entries")]
        [Permission(ServiceKeeperPermissions.ConfigRead)]
        public async Task<ConfigDirectoryEntriesDto> GetEntriesAsync(
            [FromRoute] Guid serviceId,
            [FromQuery] string? subPath = null)
        {
            var service = await GetRequiredServiceAsync(serviceId);
            var result = await _configManager.ListEntriesAsync(
                service.WorkDirectory,
                service.PreservePatternsJson,
                subPath);

            return new ConfigDirectoryEntriesDto
            {
                ServiceId = service.Id,
                ServiceName = service.ServiceName,
                WorkDirectory = result.WorkDirectory,
                CurrentSubPath = result.CurrentSubPath,
                IsTruncated = result.IsTruncated,
                MaxEntries = result.MaxEntries,
                Items = result.Items.Select(item => new ConfigEntryDto
                {
                    RelativePath = item.RelativePath,
                    Name = item.Name,
                    IsDirectory = item.IsDirectory,
                    SizeBytes = item.SizeBytes,
                    LastModifiedTime = item.LastModifiedTime,
                    IsPreserved = item.IsPreserved,
                    IsBackupFile = item.IsBackupFile,
                    IsEditable = item.IsEditable
                }).ToList()
            };
        }

        [HttpGet("{serviceId:guid}/file")]
        [Permission(ServiceKeeperPermissions.ConfigRead)]
        public async Task<ConfigFileDto> GetFileAsync(
            [FromRoute] Guid serviceId,
            [FromQuery] string relativePath)
        {
            var service = await GetRequiredServiceAsync(serviceId);
            var result = await _configManager.ReadFileAsync(
                service.WorkDirectory,
                service.PreservePatternsJson,
                relativePath);

            return new ConfigFileDto
            {
                ServiceId = service.Id,
                RelativePath = result.RelativePath,
                FileName = result.FileName,
                Content = result.Content,
                Encoding = result.Encoding,
                SizeBytes = result.SizeBytes,
                LastModifiedTime = result.LastModifiedTime,
                Sha256 = result.Sha256,
                IsPreserved = result.IsPreserved,
                IsBackupFile = result.IsBackupFile,
                IsReadOnly = result.IsReadOnly,
                IsJson = result.IsJson,
                Backups = result.Backups.Select(b => new ConfigBackupInfoDto
                {
                    RelativePath = b.RelativePath,
                    FileName = b.FileName,
                    SizeBytes = b.SizeBytes,
                    LastModifiedTime = b.LastModifiedTime
                }).ToList()
            };
        }

        [HttpPut("{serviceId:guid}/file")]
        [Permission(ServiceKeeperPermissions.ConfigEdit)]
        public async Task<SaveConfigFileResultDto> SaveFileAsync(
            [FromRoute] Guid serviceId,
            [FromBody] SaveConfigFileInput input)
        {
            if (input == null)
            {
                throw new UserFriendlyException("请求参数不能为空。");
            }

            var service = await GetRequiredServiceAsync(serviceId);
            var saveResult = await _configManager.SaveFileAsync(
                service.WorkDirectory,
                input.RelativePath,
                input.Content ?? string.Empty);

            var isRunning = IsServiceCurrentlyRunning(service);

            return new SaveConfigFileResultDto
            {
                RelativePath = saveResult.RelativePath,
                BackupRelativePath = saveResult.BackupRelativePath,
                SavedAt = saveResult.SavedAt,
                Sha256 = saveResult.Sha256,
                Encoding = saveResult.Encoding,
                SizeBytes = saveResult.SizeBytes,
                ServiceIsRunning = isRunning,
                SuggestRestart = isRunning
            };
        }

        [HttpPost("{serviceId:guid}/validate-json")]
        [Permission(ServiceKeeperPermissions.ConfigRead)]
        public async Task<JsonValidationResultDto> ValidateJsonAsync(
            [FromRoute] Guid serviceId,
            [FromBody] ValidateJsonInput input)
        {
            await GetRequiredServiceAsync(serviceId);
            var result = _configManager.ValidateJson(input?.Content ?? string.Empty);
            return new JsonValidationResultDto
            {
                IsValid = result.IsValid,
                LineNumber = result.LineNumber,
                BytePositionInLine = result.BytePositionInLine,
                ErrorMessage = result.ErrorMessage
            };
        }

        [HttpGet("{serviceId:guid}/diff")]
        [Permission(ServiceKeeperPermissions.ConfigRead)]
        public async Task<ConfigDiffDto> DiffAsync(
            [FromRoute] Guid serviceId,
            [FromQuery] string leftRelativePath,
            [FromQuery] string rightRelativePath)
        {
            var service = await GetRequiredServiceAsync(serviceId);
            var diff = await _configManager.DiffFilesAsync(
                service.WorkDirectory,
                leftRelativePath,
                rightRelativePath);

            return new ConfigDiffDto
            {
                LeftRelativePath = diff.LeftRelativePath,
                RightRelativePath = diff.RightRelativePath,
                LeftContent = diff.LeftContent,
                RightContent = diff.RightContent,
                LeftEncoding = diff.LeftEncoding,
                RightEncoding = diff.RightEncoding,
                AddedLineCount = diff.AddedLineCount,
                RemovedLineCount = diff.RemovedLineCount,
                IsFallbackDiff = diff.IsFallbackDiff,
                Lines = diff.Lines.Select(l => new ConfigDiffLineDto
                {
                    Type = l.Type,
                    LeftLineNumber = l.LeftLineNumber,
                    RightLineNumber = l.RightLineNumber,
                    Text = l.Text
                }).ToList()
            };
        }

        [HttpPost("{serviceId:guid}/restore-backup")]
        [Permission(ServiceKeeperPermissions.ConfigEdit)]
        public async Task<RestoreConfigBackupResultDto> RestoreBackupAsync(
            [FromRoute] Guid serviceId,
            [FromBody] RestoreConfigBackupInput input)
        {
            if (input == null)
            {
                throw new UserFriendlyException("请求参数不能为空。");
            }

            var service = await GetRequiredServiceAsync(serviceId);
            var restore = await _configManager.RestoreBackupAsync(
                service.WorkDirectory,
                input.TargetRelativePath,
                input.BackupRelativePath);

            var isRunning = IsServiceCurrentlyRunning(service);

            return new RestoreConfigBackupResultDto
            {
                TargetRelativePath = restore.TargetRelativePath,
                RestoredFromBackup = restore.RestoredFromBackup,
                NewBackupRelativePath = restore.NewBackupRelativePath,
                SavedAt = restore.SavedAt,
                ServiceIsRunning = isRunning,
                SuggestRestart = isRunning
            };
        }

        private bool IsServiceCurrentlyRunning(ManagedServiceEntity service)
        {
            if (service.DeployMode == ServiceDeployModeEnum.WebDirectory)
            {
                return false;
            }

            var snapshot = _monitorStore.GetSnapshot(service.Id);
            var useEntityStatus = snapshot == null ||
                                  (service.LastCheckTime.HasValue &&
                                   (!snapshot.LastCheckTime.HasValue ||
                                    service.LastCheckTime.Value > snapshot.LastCheckTime.Value));
            var effectiveStatus = useEntityStatus ? service.LastKnownStatus : snapshot!.Status;
            return effectiveStatus == ServiceStatusEnum.Running;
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
    }
}
