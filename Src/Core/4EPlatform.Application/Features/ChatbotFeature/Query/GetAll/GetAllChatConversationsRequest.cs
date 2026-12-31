namespace _4EPlatform.Application.Features.ChatbotFeature.Query.GetAll
{
    public class GetAllChatConversationsRequest
    {
        /// <summary>Searches the conversation title.</summary>
        public string? Search { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
