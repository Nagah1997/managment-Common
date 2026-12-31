using _4EPlatform.Domain.Models.Chatbot;

namespace _4EPlatform.Application.Features.ChatbotFeature.Query.GetAll
{
    /// <summary>
    /// The logged in user's conversations, newest first, optionally searched by title.
    /// </summary>
    public class GetAllChatConversationsHandler(
        IUnitOfWork _unitOfWork,
        IHttpContextAccessor _httpContextAccessor,
        IStringLocalizer<SharedResource> _stringLocalizer)
        : IRequestHandler<GetAllChatConversationsQuery, Result<GetAllChatConversationsResponse>>
    {
        public async Task<Result<GetAllChatConversationsResponse>> Handle(GetAllChatConversationsQuery query, CancellationToken cancellationToken)
        {
            var request = query.Request;
            var userId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

            var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
            var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;
            var search = request.Search?.Trim();

            var conversations = _unitOfWork.Repository<ChatConversation>()
                .GetAllAsNoTracking(x => x.UserId == userId);

            if (!string.IsNullOrWhiteSpace(search))
                conversations = conversations.Where(x => x.Title != null && x.Title.Contains(search));

            var totalItems = await conversations.CountAsync(cancellationToken);

            var list = await conversations
                .OrderByDescending(x => x.LastMessageAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new GetAllChatConversationsDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    LastMessageAt = x.LastMessageAt
                })
                .ToListAsync(cancellationToken);

            return Result<GetAllChatConversationsResponse>.Success(new GetAllChatConversationsResponse
            {
                PageIndex = pageNumber,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
                Dto = list
            }, _stringLocalizer["RetrievedSuccessfully"]);
        }
    }
}
