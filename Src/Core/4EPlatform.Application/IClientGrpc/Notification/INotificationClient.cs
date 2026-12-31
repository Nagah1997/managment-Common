using _4EPlatform.Application.Features.Notifications.DTO;

namespace _4EPlatform.Application.IClientGrpc.Notification
{
    public interface INotificationClient
    {
        public Task<SendDynamicNotificationsResponseDto> sendDynamicNotifications(SendDynamicNotificationsDto dto);
    }
}
