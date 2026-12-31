using _4EPlatform.Application.Features.ChatbotFeature.Command.Send;
using _4EPlatform.Domain.Models.Chatbot;

namespace _4EPlatform.Application.Features.ChatbotFeature
{
    public static class ChatbotResults
    {
        /// <summary>
        /// A failed chatbot call is still a saved question the front end has to show and offer to
        /// retry, so it is returned as a success carrying Status Failed and the failure message,
        /// rather than as an error that would drop the ids.
        /// </summary>
        public static Result<SendChatbotMessageResponse> FromOutcome(
            ChatConversation conversation,
            ChatMessage question,
            ChatMessage? answer,
            IStringLocalizer<SharedResource> stringLocalizer)
        {
            var response = new SendChatbotMessageResponse
            {
                ConversationId = conversation.Id,
                Title = conversation.Title,
                QuestionId = question.Id,
                Status = question.Status,
                AnswerId = answer?.Id,
                Result = ChatbotMessageSender.ToJson(answer?.RawResponse)
            };

            return Result<SendChatbotMessageResponse>.Success(
                response,
                stringLocalizer[answer is null ? "SmartServiceFailed" : "RetrievedSuccessfully"]);
        }
    }
}
