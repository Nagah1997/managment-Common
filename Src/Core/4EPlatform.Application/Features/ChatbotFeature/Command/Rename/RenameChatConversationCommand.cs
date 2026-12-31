namespace _4EPlatform.Application.Features.ChatbotFeature.Command.Rename
{
    public class RenameChatConversationCommand : IRequest<Result<RenameChatConversationResponse>>
    {
        public Guid Id { get; set; }
        public RenameChatConversationRequest Request { get; set; }
    }

    public class RenameChatConversationResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
    }
}
