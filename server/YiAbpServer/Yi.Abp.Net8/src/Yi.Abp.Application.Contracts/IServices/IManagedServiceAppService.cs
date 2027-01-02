using Microsoft.AspNetCore.Http;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Yi.Abp.Application.Contracts.Dtos.Keeper;

namespace Yi.Abp.Application.Contracts.IServices
{
    /// <summary>
    /// ServiceKeeper 托管服务应用服务接口
    /// </summary>
    public interface IManagedServiceAppService : IApplicationService
    {
        Task<PagedResultDto<ManagedServiceDto>> GetListAsync(ManagedServiceGetListInput input);

        Task<ManagedServiceDto> GetAsync(Guid id);

        Task<ManagedServiceDto> CreateAsync(ManagedServiceCreateUpdateInput input);

        Task<ManagedServiceDto> UpdateAsync(Guid id, ManagedServiceCreateUpdateInput input);

        Task DeleteAsync(Guid id);

        Task<NssmInfoDto> GetNssmInfoAsync();

        Task<ServiceControlResultDto> InstallAsync(Guid id);

        Task<ServiceControlResultDto> StartAsync(Guid id);

        Task<ServiceControlResultDto> StopAsync(Guid id);

        Task<ServiceControlResultDto> RestartAsync(Guid id);

        Task<ServiceControlResultDto> UninstallAsync(Guid id);

        Task<ServiceControlResultDto> SyncNssmConfigAsync(Guid id);

        Task<ManagedServiceDto> RefreshStatusAsync(Guid id);

        Task<ManagedServiceDto> UpdatePreservePatternsAsync(Guid id, UpdatePreservePatternsInput input);

        Task<StartupProgramDetectionDto> DetectStartupAsync(string workDirectory);

        Task<BootstrapUploadedPackageDto> UploadBootstrapPackageAsync(IFormFile file);

        Task<ManagedServiceDto> CreateFromPackageAsync(CreateServiceFromPackageInput input);
    }
}
