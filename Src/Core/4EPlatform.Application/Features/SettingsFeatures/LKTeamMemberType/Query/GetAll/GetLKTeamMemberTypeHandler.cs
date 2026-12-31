namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Query.GetAll
{
    public class GetLKTeamMemberTypeHandler : IRequestHandler<GetLKTeamMemberTypeQuery, Result<GetAllLkTeamMemberTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetLKTeamMemberTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }
        /// <summary>
        /// Retrieves a paginated list of team member types based on the specified query.
        /// </summary>
        /// <param name="request">The query containing pagination and filter criteria for team member types.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the paginated response with team member types.</returns>
        public async Task<Result<GetAllLkTeamMemberTypeResponse>> Handle(GetLKTeamMemberTypeQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<Domain.Models.LookUp.LKTeamMemberType>()
                .GetAllAsNoTracking(
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllTeamMemberTypeDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,

                })
                .ToListAsync(cancellationToken);



            var response = new GetAllLkTeamMemberTypeResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetAllLkTeamMemberTypeResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }


    }
}

