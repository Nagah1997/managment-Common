using _4EPlatform.Domain.Models.Chatbot;

namespace _4EPlatform.Application.Features.ChatbotFeature.Command.Delete
{
    /// <summary>
    /// Soft deletes a conversation. Its messages are left as they are, and are no longer
    /// reachable since every read goes through the conversation.
    /// </summary>
    public class DeleteChatConversationHandler(
        IUnitOfWork _unitOfWork,
        IHttpContextAccessor _httpContextAccessor,
        IStringLocalizer<SharedResource> _stringLocalizer)
        : IRequestHandler<DeleteChatConversationCommand, Result<DeleteChatConversationResponse>>
    {
        public async Task<Result<DeleteChatConversationResponse>> Handle(DeleteChatConversationCommand command, CancellationToken cancellationToken)
        {
            var userId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

            var conversation = await _unitOfWork.Repository<ChatConversation>()
                .GetAllAsTracking(x => x.Id == command.Id && x.UserId == userId)
                .FirstOrDefaultAsync(cancellationToken);

            if (conversation is null)
                return Result<DeleteChatConversationResponse>.Error(_stringLocalizer["NotFound"]);

            conversation.State = State.Deleted;

            await _unitOfWork.Repository<ChatConversation>().UpdateAsync(conversation);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<DeleteChatConversationResponse>.Success(
                new DeleteChatConversationResponse(),
                _stringLocalizer["DeletedSuccessfully"]);
        }
    }
}
