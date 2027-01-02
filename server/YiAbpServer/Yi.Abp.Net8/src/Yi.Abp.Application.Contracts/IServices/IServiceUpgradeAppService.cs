using Microsoft.AspNetCore.Http;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Yi.Abp.Application.Contracts.Dtos.Keeper;

namespace Yi.Abp.Application.Contracts.IServices
{
    /// <summary>
    /// ServiceKeeper 托管服务安全升级与历史备份回滚应用服务接口
    /// </summary>
    public interface IServiceUpgradeAppService : IApplicationService
    {
        Task<UploadedPackageDto> UploadPackageAsync(Guid serviceId, IFormFile file);

        Task<ServiceUpgradeLogDetailDto> ExecuteAsync(Guid serviceId, ExecuteUpgradeInput input);

        Task<UpgradeAsyncAcceptedDto> ExecuteAsyncAsync(Guid serviceId, ExecuteUpgradeInput input);

        Task<List<ServiceBackupItemDto>> GetBackupsAsync(Guid serviceId);

        Task<ServiceUpgradeLogDetailDto> RollbackAsync(Guid serviceId, ExecuteRollbackInput input);

        Task<UpgradeAsyncAcceptedDto> RollbackAsyncAsync(Guid serviceId, ExecuteRollbackInput input);

        Task<PagedResultDto<ServiceUpgradeLogDto>> GetLogsAsync(ServiceUpgradeLogGetListInput input);

        Task<ServiceUpgradeLogDetailDto> GetLogDetailAsync(Guid id);

        Task<UpgradeProgressDto> GetLogProgressAsync(Guid id);
    }
}
