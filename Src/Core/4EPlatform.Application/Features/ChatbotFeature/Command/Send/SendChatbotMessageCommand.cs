namespace _4EPlatform.Application.Features.ChatbotFeature.Command.Send
{
    public class SendChatbotMessageCommand : IRequest<Result<SendChatbotMessageResponse>>
    {
        public SendChatbotMessageRequest Request { get; set; }
    }
}
