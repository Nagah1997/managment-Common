using _4EPlatform.Application.ClientGrpc.User;
using _4EPlatform.Application.Features.Notifications.DTO;
using _4EPlatform.Application.IClientGrpc.Notification;
using _4EPlatform.Application.IClientGrpc.User;
using ControlPanel.UserManagement.Protos;
using Microsoft.Extensions.Logging;
using Notification.Aggregator.Protos;
using static Notification.Aggregator.Protos.ReceivedNotificationServices;


namespace _4EPlatform.Application.ClientGrpc.Notification
{
    public class NotificationClient : INotificationClient
    {
        private readonly ILogger<UserClient> _logger;
        private readonly ReceivedNotificationServices.ReceivedNotificationServicesClient _receivedNotificationServicesClient;

        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IUserClient _userClient;

        public NotificationClient(ILogger<UserClient> logger,
                                  ReceivedNotificationServicesClient receivedNotificationServicesClient,
                                  IStringLocalizer<SharedResource> sharedLocalizer,
                                  IUserClient userClient)
        {
            _logger = logger;
            _receivedNotificationServicesClient = receivedNotificationServicesClient;
            _sharedLocalizer = sharedLocalizer;
            _userClient = userClient;

        }

        public async Task<SendDynamicNotificationsResponseDto> sendDynamicNotifications(SendDynamicNotificationsDto dto)
        {
            var UserData = await FetchUsersByIds(dto.Receivers.Select(a => a.ReceiverId.ToString()).ToList());
            var request = new SendDynamicNotificationsRequest
            {
                CardType = (int)dto.CardType,
                ActionType = (int)dto.actionType,
                SenderId = dto.SenderId.ToString(),
                ActionUrl = dto.ActionUrl ?? string.Empty,
                SendSignalR = dto.SendSignalR,
                ReportTitle = dto.ReportTitle ?? string.Empty,
                Date = dto.Date.ToString(),
                WorkspaceKey = dto.WorkspaceKey
            };

            var usersDict = UserData.ToDictionary(u => u.UserId.ToLower(), u => u);
            var receivers = dto.Receivers.Where(r => usersDict.ContainsKey(r.ReceiverId.ToLower())).Select(r =>
                                                                                            {
                                                                                                var user = usersDict[r.ReceiverId];
                                                                                                return new ReceiversProto
                                                                                                {
                                                                                                    ReceiverId = r.ReceiverId.ToString(),
                                                                                                    ReceiverEmail = user.Email ?? string.Empty
                                                                                                };
                                                                                            }).ToList();

            request.Receivers.AddRange(receivers);

            request.DynamicFields.AddRange(dto.DynamicFields.Select(a => new DynamicFieldProto { FieldTitle = a.FieldTitle, FieldValue = a.FieldValue }).ToList());

            var response = await _receivedNotificationServicesClient.SendDynamicNotificationsAsync(request);
            return new SendDynamicNotificationsResponseDto
            {
                Message = response.Message
            };

        }


        private async Task<List<ResponseGetUserById>> FetchUsersByIds(List<string> userIds)
        {
            if (userIds == null || !userIds.Any())
                return new List<ResponseGetUserById>();

            var users = await _userClient.GetUsersByIds(
                userIds
                    .Where(id => id != string.Empty)
                    .Select(id => id.ToString())
                    .ToList()
            );

            return users ?? new List<ResponseGetUserById>();
        }

    }
}
