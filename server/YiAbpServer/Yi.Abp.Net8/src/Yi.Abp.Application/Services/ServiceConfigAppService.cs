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

            var snapshot = _monitorStore.GetSnapshot(service.Id);
            var useEntityStatus = snapshot == null ||
                                  (service.LastCheckTime.HasValue &&
                                   (!snapshot.LastCheckTime.HasValue ||
                                    service.LastCheckTime.Value > snapshot.LastCheckTime.Value));
            var effectiveStatus = useEntityStatus ? service.LastKnownStatus : snapshot!.Status;
            var isRunning = effectiveStatus == ServiceStatusEnum.Running;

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
