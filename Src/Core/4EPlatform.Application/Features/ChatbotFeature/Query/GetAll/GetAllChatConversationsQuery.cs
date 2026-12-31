namespace _4EPlatform.Application.Features.ChatbotFeature.Query.GetAll
{
    public class GetAllChatConversationsQuery : IRequest<Result<GetAllChatConversationsResponse>>
    {
        public GetAllChatConversationsRequest Request { get; set; }
    }
}
