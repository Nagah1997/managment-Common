namespace _4EPlatform.Domain.Models.Chatbot
{
    public class ChatConversation : AuditEntity<Guid>
    {
        public Guid UserId { get; set; }
        public string? Title { get; set; }
        public ChatTitleSource TitleSource { get; set; }

        /// <summary>The bcoresmart session_id, sent back with every message to keep the context.</summary>
        public string? SessionId { get; set; }
        public DateTime LastMessageAt { get; set; }
        public virtual ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }
}
