using _4EPlatform.Application.Features.ChatbotFeature.Command.Send;

namespace _4EPlatform.Application.Features.ChatbotFeature.Command.Retry
{
    public class RetryChatbotMessageCommand : IRequest<Result<SendChatbotMessageResponse>>
    {
        public Guid QuestionId { get; set; }
    }
}
