namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Query.GetAll
{
    public class GetLKUpdateDocumentRequestHandler : IRequestHandler<GetLAllLkUpdateDocumentRequestQuery, Result<GetAllUpdateDocumentRequestResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetLKUpdateDocumentRequestHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves a paginated list of update document requests matching the specified search criteria.
        /// </summary>
        /// <param name="request">The query containing search parameters and pagination details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the paginated response with update document request data.</returns>
        public async Task<Result<GetAllUpdateDocumentRequestResponse>> Handle(GetLAllLkUpdateDocumentRequestQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<LkUpdateDocumentRequest>()
                .GetAllAsNoTracking(x => string.IsNullOrWhiteSpace(request.requestdto.Search)
                                                     || x.NameAr.Contains(request.requestdto.Search)
                                                     || x.NameEn.Contains(request.requestdto.Search),

                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllUpdateDocumentRequestDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    CreateOn = x.CreatedOn

                })
                .ToListAsync(cancellationToken);



            var response = new GetAllUpdateDocumentRequestResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetAllUpdateDocumentRequestResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}

