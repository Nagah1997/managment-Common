using _4EPlatform.Application.IClientGrpc.Notification;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace _4EPlatform.Application.ClientGrpc.Notification
{

    public class NotificationBackgroundService : BackgroundService
    {
        private readonly NotificationQueue _queue;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<NotificationBackgroundService> _logger;

        public NotificationBackgroundService(
            NotificationQueue queue,
            IServiceScopeFactory scopeFactory,
            ILogger<NotificationBackgroundService> logger)
        {
            _queue = queue;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var item in _queue.ReadAllAsync(stoppingToken))
            {
                try
                {
                    BackgroundAuthContext.Token = item.AuthorizationToken;

                    BackgroundAuthContext.AcceptLanguage = item.AcceptLanguage;

                    using var scope =
                        _scopeFactory.CreateScope();

                    // الكود القديم نفسه
                    var notificationClient = scope.ServiceProvider.GetRequiredService<INotificationClient>();


                    await notificationClient.sendDynamicNotifications(item.DynamicNotification!);

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending background notification");
                }
                finally
                {
                    BackgroundAuthContext.Token = null;
                    BackgroundAuthContext.AcceptLanguage = null;
                }
            }
        }
    }
}
