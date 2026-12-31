using _4EPlatform.Domain.Models.User;

namespace _4EPlatform.Application.Features.UserFeature.GetAll
{
    internal class GetAllUsersubstituteHandler : IRequestHandler<GetAllUsersubstituteQuery, Result<GetAllUsersubstituteResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetAllUsersubstituteHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }
        /// <summary>
        /// Handles retrieving a paginated list of Usersubstitute entities and defines substitute types:
        /// 1. Fetches Usersubstitute records using no-tracking for performance optimization.
        /// 2. Filters results based on substituteTeamMemberType from the request.
        ////// Defines types of substitute team members:
        ///     LegalStudy = 1 → Represents a legal study role.
        ///    LegalCertified = 2 → Represents a certified legal role.
        ///    Legalsubstitute = 3 → Represents a substitute legal role.
        /// 3. Applies pagination (PageNumber, PageSize) and populates pagination metadata.
        /// 4. Maps entities to GetAllUsersubstituteDto.
        /// 5. Returns an error if no records are found.
        /// 6. Wraps data and pagination info into GetAllUsersubstituteResponse.
        /// 7. Returns a success result with a localized "RetrievedSuccessfully" message.
        /// 8. 
        /// </summary>
        public async Task<Result<GetAllUsersubstituteResponse>> Handle(GetAllUsersubstituteQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<Usersubstitute>()
                .GetAllAsNoTracking(x => x.substituteTeamMemberType == request.requestdto.substituteTeamMemberType,
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllUsersubstituteDto()
                {
                    Id = x.Id,
                    MainUserId = x.MainUserId,
                    substituteUserId = x.substituteUserId,
                    substituteTeamMemberType = x.substituteTeamMemberType,
                    CreateOn = x.CreatedOn

                })
                .ToListAsync(cancellationToken);


            var response = new GetAllUsersubstituteResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetAllUsersubstituteResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }


    }

}

