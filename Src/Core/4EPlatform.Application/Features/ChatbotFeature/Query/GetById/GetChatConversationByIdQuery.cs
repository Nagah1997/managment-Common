namespace _4EPlatform.Application.Features.ChatbotFeature.Query.GetById
{
    public class GetChatConversationByIdQuery : IRequest<Result<GetChatConversationByIdResponse>>
    {
        public Guid Id { get; set; }
    }
}
