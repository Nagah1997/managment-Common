using _4EPlatform.Domain.Models.Chatbot;

namespace _4EPlatform.Application.Features.ChatbotFeature.Command.Rename
{
    /// <summary>
    /// Renames a conversation. A name the user chose is kept from then on: the name the
    /// chatbot returns no longer replaces it.
    /// </summary>
    public class RenameChatConversationHandler(
        IUnitOfWork _unitOfWork,
        IHttpContextAccessor _httpContextAccessor,
        IStringLocalizer<SharedResource> _stringLocalizer)
        : IRequestHandler<RenameChatConversationCommand, Result<RenameChatConversationResponse>>
    {
        private const int MaxTitleLength = 500;

        public async Task<Result<RenameChatConversationResponse>> Handle(RenameChatConversationCommand command, CancellationToken cancellationToken)
        {
            var title = command.Request?.Title?.Trim();

            if (string.IsNullOrWhiteSpace(title))
                return Result<RenameChatConversationResponse>.Error(_stringLocalizer["ChatConversationTitleRequired"]);

            if (title.Length > MaxTitleLength)
                title = title[..MaxTitleLength];

            var userId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

            var conversation = await _unitOfWork.Repository<ChatConversation>()
                .GetAllAsTracking(x => x.Id == command.Id && x.UserId == userId)
                .FirstOrDefaultAsync(cancellationToken);

            if (conversation is null)
                return Result<RenameChatConversationResponse>.Error(_stringLocalizer["NotFound"]);

            conversation.Title = title;
            conversation.TitleSource = ChatTitleSource.User;

            await _unitOfWork.Repository<ChatConversation>().UpdateAsync(conversation);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<RenameChatConversationResponse>.Success(
                new RenameChatConversationResponse { Id = conversation.Id, Title = title },
                _stringLocalizer["UpdateSuccessfully"]);
        }
    }
}
