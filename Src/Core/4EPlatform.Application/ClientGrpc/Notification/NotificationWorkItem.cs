using _4EPlatform.Application.Features.Notifications.DTO;

namespace _4EPlatform.Application.ClientGrpc.Notification
{
    public record NotificationWorkItem(SendDynamicNotificationsDto? DynamicNotification, string? AuthorizationToken, string? AcceptLanguage);

}
