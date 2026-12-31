namespace _4EPlatform.Application.Features.ChatbotFeature.Query.GetAll
{
    public class GetAllChatConversationsResponse : ResponsePagination
    {
        public List<GetAllChatConversationsDto> Dto { get; set; }
    }

    public class GetAllChatConversationsDto
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public DateTime LastMessageAt { get; set; }
    }
}
