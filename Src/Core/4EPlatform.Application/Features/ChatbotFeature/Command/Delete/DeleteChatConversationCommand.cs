namespace _4EPlatform.Application.Features.ChatbotFeature.Command.Delete
{
    public class DeleteChatConversationCommand : IRequest<Result<DeleteChatConversationResponse>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteChatConversationResponse
    {
    }
}
