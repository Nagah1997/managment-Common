using _4EPlatform.Application.IClientGrpc.Org;
using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Domain.Models.Vacations;
using LinqKit;

namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetByUserId
{
    public class GetByUserIdVacationeHandler : IRequestHandler<GetByUserIdVacationQuery, Result<GetByUserIdVacationResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;
        private readonly IUserClient _userClient;
        private readonly IOrgClient _orgClient;
        public GetByUserIdVacationeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IUserClient userClient, IOrgClient orgClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
            _userClient = userClient;
            _orgClient = orgClient;
        }
        /// <summary>
        /// Retrieves a paginated list of vacation records for a specified user, including user information and
        /// vacation status details.
        /// </summary>
        /// <param name="request">The query containing user ID and pagination parameters.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the user's vacation response with pagination metadata.</returns>
        public async Task<Result<GetByUserIdVacationResponse>> Handle(GetByUserIdVacationQuery request, CancellationToken cancellationToken)
        {
            var today = DateTime.Now;

            var expression = await Filter(request.requestdto);
            Expression<Func<UserVacation, bool>> userIdFilter = uv => uv.UserId == request.UserId;
            expression = expression.And(userIdFilter);

            var vacationDtos = await _unitOfWork.Repository<UserVacation>()
                .GetAllAsNoTracking(expression, request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination)
                .OrderBy(a => a.CreatedOn)
                .Select(us => new VacationDto()
                {
                    VacationID = us.Id,
                    UserId = us.UserId,
                    StartDate = us.StartDate,
                    EndDate = us.EndDate,
                    TitleName = us.TitleName,
                    Description = us.Description,
                    userVacationStatues = us.StartDate > today ? UserVacationStatues.NotSatart :
                                          us.EndDate < today ? UserVacationStatues.Finshed :
                                          UserVacationStatues.InProgress
                })
                .ToListAsync(cancellationToken);

            //if (vacationDtos.Count == 0)
            //{
            //    return Result<GetByUserIdVacationResponse>.Success(new GetByUserIdVacationResponse { UserInfo = null }, _sharedLocalizer["NotFound"]);
            //}

            var users = await _userClient.GetUsersInfoByIds(request.UserId.ToString());

            return Result<GetByUserIdVacationResponse>.Success(new GetByUserIdVacationResponse
            {
                UserInfo = users,
                Vacations = vacationDtos,
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems

            }, _sharedLocalizer["RetrievedSuccessfully"]);
        }

        public async Task<Expression<Func<UserVacation, bool>>> Filter(GetByUserIdVacationRequest request)
        {
            Expression<Func<UserVacation, bool>> filter = x => true;

            var today = DateTime.Now;
            if (request.UserVacationStatues != null && request.UserVacationStatues.Count > 0)
            {
                filter = filter.And(x =>
                    (request.UserVacationStatues.Contains(UserVacationStatues.Finshed) && x.EndDate < today) ||
                    (request.UserVacationStatues.Contains(UserVacationStatues.NotSatart) && x.StartDate > today) ||
                    (request.UserVacationStatues.Contains(UserVacationStatues.InProgress) && x.StartDate <= today && x.EndDate >= today)
                );
            }
            if (request.StartDate != null)
            {
                filter = filter.And(x => x.StartDate >= request.StartDate);
            }
            if (request.EndDate != null)
            {
                filter = filter.And(x => x.EndDate <= request.EndDate);
            }
            if (!string.IsNullOrEmpty(request.Scerch))
            {
                filter = filter.And(x => x.TitleName.Contains(request.Scerch) || x.Description.Contains(request.Scerch));
            }
            return filter;


        }
    }

}
