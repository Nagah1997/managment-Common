using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Domain.View;
using ControlPanel.UserManagement.Protos;
using Infrastrucure.Context;

namespace _4EPlatform.Application.Features.EvenFeatures.Command.GetAll
{
    public class GetAllEvenHandler : IRequestHandler<GetAllEvenQuery, Result<GetAllEvenResponse>>
    {

        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        protected readonly AppDBContext _dbContext;
        private readonly IUserClient _userProto;
        private readonly UserFilterService.UserFilterServiceClient _userFilterService;

        public GetAllEvenHandler(IStringLocalizer<SharedResource> sharedLocalizer
            , AppDBContext dbContext, IUserClient userProto, UserFilterService.UserFilterServiceClient userFilterService)
        {

            _sharedLocalizer = sharedLocalizer;
            _dbContext = dbContext;
            _userProto = userProto;
            _userFilterService = userFilterService;
        }

        /// <summary>
        /// Retrieves a paginated list of events matching the specified query parameters.
        /// </summary>
        /// <param name="request">The query containing filtering, sorting, and pagination options.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the event retrieval.</returns>

        public async Task<Result<GetAllEvenResponse>> Handle(GetAllEvenQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var response = new GetAllEvenResponse();
                var UserResponse = new FilterUserResponse();

                if (!string.IsNullOrEmpty(request.Request.Search))
                {
                    UserResponse = _userFilterService.FilterUser(
                        new FilterUserRequest { SearchText = request.Request.Search });
                }

                var query = _dbContext.Set<AllHistoryView>()
                    .AsNoTracking()
                    .Where(x =>
                        (string.IsNullOrEmpty(request.Request.Search)
                            || x.StudyCode == request.Request.Search
                            || x.StudyTransactionNumber == request.Request.Search
                            || UserResponse.Id.Contains(x.CreatedBy.ToString())) &&

                        (request.Request.OrgType == null || !request.Request.OrgType.Any()
                            || request.Request.OrgType.Contains((OrgTypeEven)x.NumberTable)) &&

                        (request.Request.StudyType == null || x.StudyType == request.Request.StudyType) &&
                        (request.Request.UserId == null || x.CreatedBy == request.Request.UserId) &&
                        (request.Request.HistoryAction == null || x.HistoryAction == request.Request.HistoryAction) &&
                        (request.Request.DateFrom == null || x.CreatedOn >= request.Request.DateFrom) &&
                        (request.Request.DateTo == null || x.CreatedOn <= request.Request.DateTo)
                    );

                var orderedQuery = query.OrderByDescending(x => x.CreatedOn);

                var pageNumber = request.Request.PageNumber <= 0 ? 1 : request.Request.PageNumber;
                var pageSize = request.Request.PageSize <= 0 ? 10 : request.Request.PageSize;

                var count = orderedQuery.Count();

                var items = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                response.PageIndex = pageNumber;
                response.PageSize = pageSize;
                response.TotalItems = count;
                response.TotalPages = (int)Math.Ceiling(count / (double)pageSize);

                // Users
                var Ids = items.Select(x => x.CreatedBy.ToString()).Distinct().ToList();

                Ids.AddRange(items
                    .Where(x => x.ToTeamMemberUserId != null)
                    .Select(x => x.ToTeamMemberUserId.ToString())
                    .Distinct());

                var UserData = await _userProto.GetUsersByIds(Ids);

                var usersLookup = UserData
                    .ToDictionary(u => Guid.Parse(u.UserId), u => u.UserName);

                var result = items
                    .Select(x => new GetAllEvenDto
                    {
                        Id = x.Id,
                        Code = x.StudyCode,
                        TableName = x.TableName,
                        CreatedBy = x.CreatedBy,
                        HistoryAction = x.HistoryAction,
                        Date = x.CreatedOn,
                        OldValue = x.OldValue,
                        NewValue = x.NewValue,
                        StudyType = x.StudyType,
                        TransactionNumber = x.StudyTransactionNumber,
                        OrgType = (OrgTypeEven)x.NumberTable,
                        UserName = usersLookup.ContainsKey(x.CreatedBy) ? usersLookup[x.CreatedBy] : "",
                        UserNameType = x.FromMemberType,
                        StudyId = x.StudyId,
                        Note = x.Note,
                        ToTeamMemberId = x.ToTeamMemberId,
                        ToTeamMemberUserId = x.ToTeamMemberUserId,
                        ToTeamMemberUserName = x.ToTeamMemberUserId.HasValue &&
                                               usersLookup.ContainsKey(x.ToTeamMemberUserId.Value)
                                               ? usersLookup[x.ToTeamMemberUserId.Value]
                                               : "",
                        ToTeamMemberType = x.ToTeamMemberType,
                    })
                    .ToList();

                response.AllEvenList.AddRange(result);

                return Result<GetAllEvenResponse>.Success(
                    response,
                    _sharedLocalizer["RetrievedSuccessfully"]);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
