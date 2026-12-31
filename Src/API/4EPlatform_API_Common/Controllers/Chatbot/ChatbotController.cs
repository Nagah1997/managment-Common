using _4EPlatform.Application.Features.ChatbotFeature.Command.Delete;
using _4EPlatform.Application.Features.ChatbotFeature.Command.Rename;
using _4EPlatform.Application.Features.ChatbotFeature.Command.Retry;
using _4EPlatform.Application.Features.ChatbotFeature.Command.Send;
using _4EPlatform.Application.Features.ChatbotFeature.Query.GetAll;
using _4EPlatform.Application.Features.ChatbotFeature.Query.GetById;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Chatbot
{
    /// <summary>
    /// Smart chatbot with saved conversations. Questions are proxied to bcoresmart /chatbot, and
    /// every question and answer is stored on our side so a conversation can be reopened later
    /// exactly as it happened. Each user only sees their own conversations.
    /// </summary>
    public class ChatbotController(IMediator _mediator) : BaseController
    {
        /// <summary>Asks a question. Without ConversationId it starts a new conversation.</summary>
        [HttpPost]
        public async Task<Result<SendChatbotMessageResponse>> Send([FromForm] SendChatbotMessageRequest DTO)
            => await _mediator.Send(new SendChatbotMessageCommand { Request = DTO });

        /// <summary>Sends a failed question again with its saved files.</summary>
        [HttpPost("Messages/{id:guid}/Retry")]
        public async Task<Result<SendChatbotMessageResponse>> Retry(Guid id)
            => await _mediator.Send(new RetryChatbotMessageCommand { QuestionId = id });

        /// <summary>The previous conversations, newest first, searchable by title.</summary>
        [HttpGet("Conversations")]
        public async Task<Result<GetAllChatConversationsResponse>> GetAll([FromQuery] GetAllChatConversationsRequest DTO)
            => await _mediator.Send(new GetAllChatConversationsQuery { Request = DTO });

        /// <summary>A whole conversation with its messages and files.</summary>
        [HttpGet("Conversations/{id:guid}")]
        public async Task<Result<GetChatConversationByIdResponse>> GetById(Guid id)
            => await _mediator.Send(new GetChatConversationByIdQuery { Id = id });

        [HttpPut("Conversations/{id:guid}")]
        public async Task<Result<RenameChatConversationResponse>> Rename(Guid id, [FromBody] RenameChatConversationRequest DTO)
            => await _mediator.Send(new RenameChatConversationCommand { Id = id, Request = DTO });

        [HttpDelete("Conversations/{id:guid}")]
        public async Task<Result<DeleteChatConversationResponse>> Delete(Guid id)
            => await _mediator.Send(new DeleteChatConversationCommand { Id = id });
    }
}
