namespace _4EPlatform.Application.Features.IdentityTypes.Query.GetAll
{
    public class GetAllIdentityTypeQueryHandler : IRequestHandler<GetAllLIdentityTypeQuery, Result<GetAllIdentityTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetAllIdentityTypeQueryHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves a paginated list of identity types based on the specified query parameters.
        /// </summary>
        /// <param name="request">The query containing pagination and filter information for identity types.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the list of identity types and pagination details.</returns>

        public async Task<Result<GetAllIdentityTypeResponse>> Handle(GetAllLIdentityTypeQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<LKStudyDirection>()
                .GetAllAsNoTracking(
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllIdentityTypeDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    CreateOn = x.CreatedOn
                })
                .ToListAsync(cancellationToken);




            var response = new GetAllIdentityTypeResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetAllIdentityTypeResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }
}
