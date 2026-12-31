using _4EPlatform.Application.Features.Notifications.DTO;

namespace _4EPlatform.Application.ClientGrpc.Notification
{
    public class BackgroundNotificationClient
    {
        private readonly NotificationQueue _queue;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public BackgroundNotificationClient(
            NotificationQueue queue,
            IHttpContextAccessor httpContextAccessor)
        {
            _queue = queue;
            _httpContextAccessor = httpContextAccessor;
        }

        public Task SendDynamicNotifications(SendDynamicNotificationsDto dto)
        {
            var headers = _httpContextAccessor.HttpContext?.Request.Headers;

            _queue.Enqueue(new NotificationWorkItem(DynamicNotification: dto, AuthorizationToken: headers?["Authorization"].ToString(), AcceptLanguage: headers?["Accept-Language"].ToString()));

            return Task.CompletedTask;
        }

    }
}
