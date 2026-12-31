namespace _4EPlatform.Application.Features.ChatbotFeature.Command.Send
{
    /// <summary>
    /// A question to the chatbot. Leave ConversationId empty to start a new conversation, or
    /// pass it to continue one. Either a written Question or a QuestionAudio is required.
    /// </summary>
    public class SendChatbotMessageRequest
    {
        public Guid? ConversationId { get; set; }
        public string? Question { get; set; }
        public IFormFile? QuestionAudio { get; set; }
        public List<IFormFile>? File { get; set; }
        public bool? BypassCache { get; set; }
    }
}
