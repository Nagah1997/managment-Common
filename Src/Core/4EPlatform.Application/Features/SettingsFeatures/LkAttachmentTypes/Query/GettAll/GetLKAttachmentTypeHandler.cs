namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Query.GettAll
{
    internal class GetLKAttachmentTypeHandler : IRequestHandler<GetLKAttachmentTypeQuery, Result<GetAllLkAttachmentTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetLKAttachmentTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves a paginated list of attachment types matching the search criteria and returns pagination details
        /// along with the last update date.
        /// </summary>
        /// <param name="request">The query containing search parameters and pagination information.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the response with the list of attachment types and pagination details.</returns>

        public async Task<Result<GetAllLkAttachmentTypeResponse>> Handle(GetLKAttachmentTypeQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<LkAttachmentType>()
                .GetAllAsNoTracking(x => string.IsNullOrEmpty(request.requestdto.Search)
                                                     || x.NameAr.Contains(request.requestdto.Search)
                                                     || x.NameEn.Contains(request.requestdto.Search),
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllAttachmentTypeDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    CreateOn = x.CreatedOn,
                })
                .ToListAsync(cancellationToken);

            var lastUpdateDate = await _unitOfWork.Repository<LkAttachmentType>()
                     .GetAllAsNoTracking(x => x.State == State.NotDeleted)
                    .MaxAsync(x => (DateTime?)x.CreatedOn, cancellationToken);


            var response = new GetAllLkAttachmentTypeResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list,
                LastUpdateDate = lastUpdateDate,

            };

            return Result<GetAllLkAttachmentTypeResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }


    }
}


