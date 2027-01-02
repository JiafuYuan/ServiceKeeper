using Volo.Abp.Application.Services;
using Yi.Abp.Application.Contracts.Dtos.Keeper;

namespace Yi.Abp.Application.Contracts.IServices
{
    /// <summary>
    /// 托管服务配置文件在线浏览、读取、校验与保存应用服务接口
    /// </summary>
    public interface IServiceConfigAppService : IApplicationService
    {
        Task<ConfigDirectoryEntriesDto> GetEntriesAsync(Guid serviceId, string? subPath = null);

        Task<ConfigDirectoryEntriesDto> BrowseDirectoryAsync(string workDirectory, string? subPath = null);

        Task<HostFsListDto> BrowseHostFsAsync(string? path = null, string? mode = null);

        Task<ConfigFileDto> GetFileAsync(Guid serviceId, string relativePath);

        Task<SaveConfigFileResultDto> SaveFileAsync(Guid serviceId, SaveConfigFileInput input);

        Task<JsonValidationResultDto> ValidateJsonAsync(Guid serviceId, ValidateJsonInput input);

        Task<ConfigDiffDto> DiffAsync(Guid serviceId, string leftRelativePath, string rightRelativePath);

        Task<RestoreConfigBackupResultDto> RestoreBackupAsync(Guid serviceId, RestoreConfigBackupInput input);
    }
}
