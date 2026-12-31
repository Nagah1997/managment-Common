using _4EPlatform.Domain.Models.Chatbot;

namespace _4EPlatform.Application.Features.ChatbotFeature.Query.GetById
{
    /// <summary>
    /// A whole conversation exactly as it happened: every question in the order it was asked,
    /// each followed by its answer. Ordering goes through QuestionId rather than the answer's own
    /// date, so a retried question still has its answer right after it.
    /// </summary>
    public class GetChatConversationByIdHandler(
        IUnitOfWork _unitOfWork,
        IHttpContextAccessor _httpContextAccessor,
        IStringLocalizer<SharedResource> _stringLocalizer)
        : IRequestHandler<GetChatConversationByIdQuery, Result<GetChatConversationByIdResponse>>
    {
        public async Task<Result<GetChatConversationByIdResponse>> Handle(GetChatConversationByIdQuery query, CancellationToken cancellationToken)
        {
            var userId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

            var conversation = await _unitOfWork.Repository<ChatConversation>()
                .GetAllAsNoTracking(x => x.Id == query.Id && x.UserId == userId)
                .Include(x => x.Messages)
                    .ThenInclude(x => x.Attachments)
                .AsSplitQuery()
                .FirstOrDefaultAsync(cancellationToken);

            if (conversation is null)
                return Result<GetChatConversationByIdResponse>.Error(_stringLocalizer["NotFound"]);

            var answers = conversation.Messages
                .Where(x => x.Role == ChatMessageRole.Assistant && x.QuestionId != null)
                .ToLookup(x => x.QuestionId!.Value);

            var messages = new List<ChatMessageDto>();

            foreach (var question in conversation.Messages
                         .Where(x => x.Role == ChatMessageRole.User)
                         .OrderBy(x => x.CreatedOn))
            {
                messages.Add(ToDto(question));
                messages.AddRange(answers[question.Id].OrderBy(x => x.CreatedOn).Select(ToDto));
            }

            return Result<GetChatConversationByIdResponse>.Success(new GetChatConversationByIdResponse
            {
                Id = conversation.Id,
                Title = conversation.Title,
                Messages = messages
            }, _stringLocalizer["RetrievedSuccessfully"]);
        }

        private static ChatMessageDto ToDto(ChatMessage message) => new()
        {
            Id = message.Id,
            Role = message.Role,
            Content = message.Content,
            Status = message.Status,
            CreatedAt = message.CreatedOn,
            QuestionId = message.QuestionId,
            Result = ChatbotMessageSender.ToJson(message.RawResponse),
            Attachments = message.Attachments
                .OrderBy(a => a.CreatedOn)
                .Select(a => new ChatAttachmentDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Path = a.Path,
                    ContentType = a.ContentType,
                    Type = a.Type
                })
                .ToList()
        };
    }
}
