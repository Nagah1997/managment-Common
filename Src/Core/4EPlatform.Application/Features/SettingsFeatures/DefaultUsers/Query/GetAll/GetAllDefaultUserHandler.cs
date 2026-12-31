using _4EPlatform.Application.IClientGrpc.User;

namespace _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Query.GetAll
{
    public class GetAllDefaultUserHandler : IRequestHandler<GetAllDefaultUserQuery, Result<GetAllDefaultUserResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;
        private readonly IUserClient _userClient;
        public GetAllDefaultUserHandler(IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer, IUserClient userClient)


        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
            _userClient = userClient;
        }

        /// <summary>
        /// Retrieves a paginated list of default users based on the specified query parameters.
        /// </summary>
        /// <param name="request">The query parameters used to filter and paginate the list of default users.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the response with the list of default users and pagination information.</returns>

        public async Task<Result<GetAllDefaultUserResponse>> Handle(GetAllDefaultUserQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<DefaultUser>()
                            .GetAllAsNoTracking(x =>
                            (request.Request.TeamMemberType == null || x.TeamMemberType == request.Request.TeamMemberType)
                            && (request.Request.OrgType == null || x.OrgType == request.Request.OrgType),

                            request.Request.PageNumber,
                            request.Request.PageSize,
                             ref _ResponsePagination
                            ).Select(x => new DefaultUserDto()
                            {
                                Id = x.Id,
                                UserId = x.UserId,
                                OrgType = x.OrgType,
                                TeamMemberType = x.TeamMemberType,
                                MemberWeight = x.MemberWeight,

                            })
                            .ToListAsync(cancellationToken);
            var UsersInfo = await _userClient.GetUsersByIds(list.Select(x => x.UserId.ToString()).ToList());
            var UsersInfoDictionry = UsersInfo.ToDictionary(u => Guid.Parse(u.UserId), u => u);

            foreach (var defaultUsers in list)
            {
                if (UsersInfoDictionry.TryGetValue(defaultUsers.UserId, out var userData))
                {
                    defaultUsers.UserfullName = $"{userData.FirstName + " " + userData.SecondName + " " + userData.ThirdName + " " + userData.FourthName}";
                    defaultUsers.UserImageUel = userData.ImgUrl;
                }
            }




            var response = new GetAllDefaultUserResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                DefaultUsers = list

            };

            return Result<GetAllDefaultUserResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
