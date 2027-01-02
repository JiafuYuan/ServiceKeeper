using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
using Yi.Framework.Rbac.Domain.Authorization;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.Application.Services
{
    /// <summary>
    /// ServiceKeeper 多渠道异常告警配置与发送历史应用服务
    /// </summary>
    [Authorize]
    [Route("api/app/notification")]
    public class NotificationAppService : ApplicationService, INotificationAppService
    {
        public const int MinCooldownMinutes = 0;
        public const int MaxCooldownMinutes = 1440;

        private static readonly JsonSerializerOptions EventsJsonOptions = new()
        {
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly ISqlSugarRepository<NotificationChannelEntity, Guid> _channelRepository;
        private readonly ISqlSugarRepository<NotificationRecordEntity, Guid> _recordRepository;
        private readonly IAlertDispatcher _alertDispatcher;
        private readonly INotificationSecretProtector _secretProtector;
        private readonly IGuidGenerator _guidGenerator;
        private readonly ICurrentUser _currentUser;

        public NotificationAppService(
            ISqlSugarRepository<NotificationChannelEntity, Guid> channelRepository,
            ISqlSugarRepository<NotificationRecordEntity, Guid> recordRepository,
            IAlertDispatcher alertDispatcher,
            INotificationSecretProtector secretProtector,
            IGuidGenerator guidGenerator,
            ICurrentUser currentUser)
        {
            _channelRepository = channelRepository;
            _recordRepository = recordRepository;
            _alertDispatcher = alertDispatcher;
            _secretProtector = secretProtector;
            _guidGenerator = guidGenerator;
            _currentUser = currentUser;
        }

        [HttpGet("channels")]
        [Permission(ServiceKeeperPermissions.NotifyList)]
        public async Task<List<NotificationChannelDto>> GetChannelsAsync()
        {
            var entities = await _channelRepository._DbQueryable
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreationTime)
                .ToListAsync();

            return entities.Select(MapToChannelDto).ToList();
        }

        [HttpGet("channels/{id:guid}")]
        [Permission(ServiceKeeperPermissions.NotifyList)]
        public async Task<NotificationChannelDto> GetChannelAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredChannelAsync(id);
            return MapToChannelDto(entity);
        }

        [HttpPost("channels")]
        [Permission(ServiceKeeperPermissions.NotifyEdit)]
        public async Task<NotificationChannelDto> CreateChannelAsync([FromBody] NotificationChannelCreateUpdateInput input)
        {
            ValidateBaseInput(input);

            var normalizedConfigJson = NotificationConfigSanitizer.MergeAndValidateConfigJson(
                input.ChannelType,
                input.ConfigJson,
                secretProtector: _secretProtector);
            var subscribedEventsJson = NormalizeSubscribedEventsJson(input.SubscribedEvents, input.SubscribedEventsJson);

            var now = DateTime.Now;
            var entity = new NotificationChannelEntity(_guidGenerator.Create())
            {
                Name = input.Name.Trim(),
                ChannelType = input.ChannelType,
                IsEnabled = input.IsEnabled,
                ConfigJson = normalizedConfigJson,
                SubscribedEventsJson = subscribedEventsJson,
                CooldownMinutes = input.CooldownMinutes,
                IsDeleted = false,
                CreationTime = now,
                CreatorId = _currentUser.Id
            };

            await _channelRepository.InsertAsync(entity);
            return MapToChannelDto(entity);
        }

        [HttpPut("channels/{id:guid}")]
        [Permission(ServiceKeeperPermissions.NotifyEdit)]
        public async Task<NotificationChannelDto> UpdateChannelAsync(
            [FromRoute] Guid id,
            [FromBody] NotificationChannelCreateUpdateInput input)
        {
            ValidateBaseInput(input);

            var entity = await GetRequiredChannelAsync(id);
            var normalizedConfigJson = NotificationConfigSanitizer.MergeAndValidateConfigJson(
                input.ChannelType,
                input.ConfigJson,
                existingChannelType: entity.ChannelType,
                existingConfigJson: entity.ConfigJson,
                secretProtector: _secretProtector);
            var subscribedEventsJson = NormalizeSubscribedEventsJson(input.SubscribedEvents, input.SubscribedEventsJson);

            entity.Name = input.Name.Trim();
            entity.ChannelType = input.ChannelType;
            entity.IsEnabled = input.IsEnabled;
            entity.ConfigJson = normalizedConfigJson;
            entity.SubscribedEventsJson = subscribedEventsJson;
            entity.CooldownMinutes = input.CooldownMinutes;
            entity.LastModificationTime = DateTime.Now;
            entity.LastModifierId = _currentUser.Id;

            await _channelRepository.UpdateAsync(entity);
            return MapToChannelDto(entity);
        }

        [HttpDelete("channels/{id:guid}")]
        [Permission(ServiceKeeperPermissions.NotifyEdit)]
        public async Task DeleteChannelAsync([FromRoute] Guid id)
        {
            var entity = await GetRequiredChannelAsync(id);
            entity.IsDeleted = true;
            entity.LastModificationTime = DateTime.Now;
            entity.LastModifierId = _currentUser.Id;
            await _channelRepository.UpdateAsync(entity);
        }

        [HttpPost("channels/{id:guid}/test")]
        [Permission(ServiceKeeperPermissions.NotifyTest)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<NotificationTestResultDto> TestChannelAsync([FromRoute] Guid id)
        {
            var result = await _alertDispatcher.SendTestAsync(id);
            return new NotificationTestResultDto
            {
                RecordId = result.RecordId,
                ChannelId = result.ChannelId,
                ChannelName = result.ChannelName,
                ChannelType = result.ChannelType,
                IsSuccess = result.IsSuccess,
                ErrorMessage = result.ErrorMessage,
                SentAt = result.SentAt,
                DurationMs = result.DurationMs
            };
        }

        [HttpGet("records")]
        [Permission(ServiceKeeperPermissions.NotifyList)]
        public async Task<PagedResultDto<NotificationRecordDto>> GetRecordsAsync(
            [FromQuery] NotificationRecordGetListInput input)
        {
            input ??= new NotificationRecordGetListInput();
            var pageIndex = input.SkipCount <= 0 ? 1 : input.SkipCount;
            var pageSize = input.MaxResultCount <= 0 ? 20 : Math.Min(input.MaxResultCount, 200);
            var keyword = input.Keyword?.Trim();

            RefAsync<int> total = 0;
            var entities = await _recordRepository._DbQueryable
                .WhereIF(input.ChannelId.HasValue, x => x.ChannelId == input.ChannelId!.Value)
                .WhereIF(input.EventType.HasValue, x => x.EventType == input.EventType!.Value)
                .WhereIF(input.IsSuccess.HasValue, x => x.IsSuccess == input.IsSuccess!.Value)
                .WhereIF(input.IsSuppressed.HasValue, x => x.IsSuppressed == input.IsSuppressed!.Value)
                .WhereIF(!string.IsNullOrWhiteSpace(keyword),
                    x => x.ChannelName.Contains(keyword!) ||
                         (x.ServiceName != null && x.ServiceName.Contains(keyword!)) ||
                         x.Title.Contains(keyword!) ||
                         x.Content.Contains(keyword!) ||
                         (x.ErrorMessage != null && x.ErrorMessage.Contains(keyword!)))
                .OrderByDescending(x => x.SentAt)
                .ToPageListAsync(pageIndex, pageSize, total);

            var items = entities.Select(MapToRecordDto).ToList();
            return new PagedResultDto<NotificationRecordDto>(total, items);
        }

        private async Task<NotificationChannelEntity> GetRequiredChannelAsync(Guid id)
        {
            var entity = await _channelRepository.GetFirstAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null)
            {
                throw new UserFriendlyException("未找到指定的通知渠道记录。");
            }

            return entity;
        }

        private static void ValidateBaseInput(NotificationChannelCreateUpdateInput? input)
        {
            if (input == null)
            {
                throw new UserFriendlyException("请求参数不能为空。");
            }

            if (string.IsNullOrWhiteSpace(input.Name))
            {
                throw new UserFriendlyException("渠道名称不能为空。");
            }

            var trimmedName = input.Name.Trim();
            if (trimmedName.Length > 128)
            {
                throw new UserFriendlyException("渠道名称长度不能超过 128 个字符。");
            }

            NssmExecutor.ValidateNoControlChars(trimmedName, "渠道名称");

            if (!Enum.IsDefined(typeof(NotificationChannelTypeEnum), input.ChannelType))
            {
                throw new UserFriendlyException($"不支持的通知渠道类型：{input.ChannelType}。");
            }

            if (input.CooldownMinutes < MinCooldownMinutes || input.CooldownMinutes > MaxCooldownMinutes)
            {
                throw new UserFriendlyException($"防告警风暴冷却时间必须在 {MinCooldownMinutes}~{MaxCooldownMinutes} 分钟之间。");
            }
        }

        private static string NormalizeSubscribedEventsJson(
            List<AlertEventTypeEnum>? events,
            string? eventsJson)
        {
            List<AlertEventTypeEnum> parsed;
            if (events != null)
            {
                foreach (var evt in events)
                {
                    if (!Enum.IsDefined(typeof(AlertEventTypeEnum), evt))
                    {
                        throw new UserFriendlyException($"包含非法的告警事件类型：{evt}。");
                    }
                }

                parsed = events
                    .Where(e => e != AlertEventTypeEnum.Test)
                    .Distinct()
                    .ToList();
            }
            else if (!string.IsNullOrWhiteSpace(eventsJson))
            {
                parsed = AlertDispatcher.ParseSubscribedEvents(eventsJson)
                    .Where(e => e != AlertEventTypeEnum.Test)
                    .Distinct()
                    .ToList();
            }
            else
            {
                parsed = new List<AlertEventTypeEnum>();
            }

            return JsonSerializer.Serialize(parsed, EventsJsonOptions);
        }

        private static NotificationChannelDto MapToChannelDto(NotificationChannelEntity entity)
        {
            return new NotificationChannelDto
            {
                Id = entity.Id,
                Name = entity.Name,
                ChannelType = entity.ChannelType,
                IsEnabled = entity.IsEnabled,
                ConfigJson = NotificationConfigSanitizer.SanitizeConfigJson(entity.ChannelType, entity.ConfigJson),
                SubscribedEvents = AlertDispatcher.ParseSubscribedEvents(entity.SubscribedEventsJson),
                CooldownMinutes = entity.CooldownMinutes,
                LastTestTime = entity.LastTestTime,
                LastTestSuccess = entity.LastTestSuccess,
                CreationTime = entity.CreationTime,
                LastModificationTime = entity.LastModificationTime
            };
        }

        private static NotificationRecordDto MapToRecordDto(NotificationRecordEntity entity)
        {
            return new NotificationRecordDto
            {
                Id = entity.Id,
                ChannelId = entity.ChannelId,
                ChannelName = entity.ChannelName,
                ChannelType = entity.ChannelType,
                ServiceId = entity.ServiceId,
                ServiceName = entity.ServiceName,
                EventType = entity.EventType,
                Title = entity.Title,
                Content = entity.Content,
                IsSuccess = entity.IsSuccess,
                IsSuppressed = entity.IsSuppressed,
                ErrorMessage = entity.ErrorMessage,
                SentAt = entity.SentAt,
                DurationMs = entity.DurationMs
            };
        }
    }
}
