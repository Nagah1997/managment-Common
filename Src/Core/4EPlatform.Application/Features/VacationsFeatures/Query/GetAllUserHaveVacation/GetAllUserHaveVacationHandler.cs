using _4EPlatform.Application.IClientGrpc.Org;
using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Domain.Models.Vacations;

namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetAllUserHaveVacation
{
    public class GetAllUserHaveVacationHandler : IRequestHandler<GetAllUserHaveVacationQuery, Result<GetAllUserHaveVacationResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;
        private readonly IUserClient _userClient;
        private readonly IOrgClient _orgClient;
        public GetAllUserHaveVacationHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IUserClient userClient, IOrgClient orgClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
            _userClient = userClient;
            _orgClient = orgClient;
        }

        /// <summary>
        /// Retrieves the users who have at least one vacation
        /// and returns their basic user information.
        /// </summary>
        /// <param name="request">
        /// Contains the query parameters used to retrieve users.
        /// </param>
        /// <param name="cancellationToken">
        /// A token used to cancel the operation.
        /// </param>
        /// <returns>
        /// A result containing the users who have vacations.
        /// </returns>


        public async Task<Result<GetAllUserHaveVacationResponse>> Handle(GetAllUserHaveVacationQuery request, CancellationToken cancellationToken)
        {

            var userIds = await _unitOfWork.Repository<UserVacation>()
                .GetAllNoTracking()
                .Select(us => us.UserId.ToString())
                .ToListAsync(cancellationToken);




            var userByIds = await _userClient.GetUsersByIds(userIds);

            var userHaveVacationDtos = userByIds.Select(a => new GetAllUserHaveVacationDto
            {
                UserId = Guid.Parse(a.UserId),
                FirstName = a.FirstName,
                SecondName = a.SecondName,
                FourthName = a.FourthName,
                ThirdName = a.ThirdName,
                UserName = a.UserName,
            }).ToList();

            return Result<GetAllUserHaveVacationResponse>.Success(new GetAllUserHaveVacationResponse
            {
                dto = userHaveVacationDtos,

            }, _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }

}
