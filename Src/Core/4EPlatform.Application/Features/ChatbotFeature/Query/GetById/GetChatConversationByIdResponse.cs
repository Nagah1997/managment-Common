using System.Text.Json;

namespace _4EPlatform.Application.Features.ChatbotFeature.Query.GetById
{
    public class GetChatConversationByIdResponse
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public List<ChatMessageDto> Messages { get; set; } = new();
    }

    public class ChatMessageDto
    {
        public Guid Id { get; set; }
        public ChatMessageRole Role { get; set; }

        /// <summary>The question text, for user messages.</summary>
        public string? Content { get; set; }

        public ChatMessageStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        /// <summary>For an answer, the question it answers.</summary>
        public Guid? QuestionId { get; set; }

        public List<ChatAttachmentDto> Attachments { get; set; } = new();

        /// <summary>The bcoresmart response as a JSON object, for assistant messages.</summary>
        public JsonElement? Result { get; set; }
    }

    public class ChatAttachmentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string? ContentType { get; set; }
        public ChatAttachmentType Type { get; set; }
    }
}
