namespace _4EPlatform.Domain.Models.Chatbot
{
    /// <summary>
    /// One row per question and one per answer. An answer points to its question through
    /// QuestionId, so a retried question keeps its answer right after it.
    /// </summary>
    public class ChatMessage : AuditEntity<Guid>
    {
        public Guid ConversationId { get; set; }
        public virtual ChatConversation Conversation { get; set; }

        public ChatMessageRole Role { get; set; }

        /// <summary>The question text, for user messages.</summary>
        public string? Content { get; set; }

        /// <summary>The bcoresmart response body exactly as returned, for assistant messages.</summary>
        public string? RawResponse { get; set; }

        public ChatMessageStatus Status { get; set; }

        /// <summary>Sent with the question so a retry repeats the same request.</summary>
        public bool? BypassCache { get; set; }

        public Guid? QuestionId { get; set; }

        public virtual ICollection<ChatMessageAttachment> Attachments { get; set; } = new List<ChatMessageAttachment>();
    }
}
