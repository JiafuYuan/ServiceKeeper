using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Yi.Abp.Application.Contracts.Dtos.Keeper;

namespace Yi.Abp.Application.Contracts.IServices
{
    /// <summary>
    /// ServiceKeeper 告警通知渠道管理与发送历史查询应用服务接口
    /// </summary>
    public interface INotificationAppService : IApplicationService
    {
        Task<List<NotificationChannelDto>> GetChannelsAsync();

        Task<NotificationChannelDto> GetChannelAsync(Guid id);

        Task<NotificationChannelDto> CreateChannelAsync(NotificationChannelCreateUpdateInput input);

        Task<NotificationChannelDto> UpdateChannelAsync(Guid id, NotificationChannelCreateUpdateInput input);

        Task DeleteChannelAsync(Guid id);

        Task<NotificationTestResultDto> TestChannelAsync(Guid id);

        Task<PagedResultDto<NotificationRecordDto>> GetRecordsAsync(NotificationRecordGetListInput input);
    }
}
