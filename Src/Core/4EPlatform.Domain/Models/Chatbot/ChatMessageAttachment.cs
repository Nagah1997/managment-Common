namespace _4EPlatform.Domain.Models.Chatbot
{
    public class ChatMessageAttachment : AuditEntity<Guid>
    {
        public Guid MessageId { get; set; }
        public virtual ChatMessage Message { get; set; }

        public string Name { get; set; }
        public string Path { get; set; }
        public string? ContentType { get; set; }
        public ChatAttachmentType Type { get; set; }
    }
}
