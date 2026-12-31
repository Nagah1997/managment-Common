namespace _4EPlatform.Application.Features.Notifications.DTO
{
    public class SendDynamicNotificationsDto
    {
        public CardType CardType { get; set; }

        public ActionType actionType { get; set; }

        public Guid SenderId { get; set; }

        public List<ReceiverDto> Receivers { get; set; } = new();

        public List<DynamicFieldDto> DynamicFields { get; set; } = new();

        public string ActionUrl { get; set; }

        public bool SendSignalR { get; set; }

        public string ReportTitle { get; set; }

        public DateTime Date { get; set; }

        public long WorkspaceKey { get; set; }
    }
    public class ReceiverDto
    {
        public string ReceiverId { get; set; }

        public string ReceiverEmail { get; set; }
    }
    public class DynamicFieldDto
    {
        public string FieldTitle { get; set; }

        public string FieldValue { get; set; }
    }
}
