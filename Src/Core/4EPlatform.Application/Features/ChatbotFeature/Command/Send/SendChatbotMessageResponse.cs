using System.Text.Json;

namespace _4EPlatform.Application.Features.ChatbotFeature.Command.Send
{
    /// <summary>
    /// Returned by both send and retry. When the chatbot call fails the question is still saved,
    /// so Status is Failed, AnswerId and Result are null, and QuestionId is what Retry takes.
    /// </summary>
    public class SendChatbotMessageResponse
    {
        public Guid ConversationId { get; set; }
        public string? Title { get; set; }
        public Guid QuestionId { get; set; }
        public ChatMessageStatus Status { get; set; }
        public Guid? AnswerId { get; set; }

        /// <summary>The bcoresmart response as a JSON object.</summary>
        public JsonElement? Result { get; set; }
    }
}
