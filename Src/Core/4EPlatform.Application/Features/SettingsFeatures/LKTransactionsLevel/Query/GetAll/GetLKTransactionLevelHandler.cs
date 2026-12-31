namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetAll
{
    public class GetLKTransactionLevelHandler : IRequestHandler<GetLKTransactionLevelQuery, Result<GetAllLkTransactionLevelResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetLKTransactionLevelHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }
        /// <summary>
        /// Retrieves a paginated list of transaction levels matching the specified search criteria.
        /// </summary>
        /// <param name="request">The query containing search parameters and pagination details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with transaction levels and pagination information.</returns>
        public async Task<Result<GetAllLkTransactionLevelResponse>> Handle(GetLKTransactionLevelQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<LKTransactionLevel>()
                .GetAllAsNoTracking(x => string.IsNullOrWhiteSpace(request.requestdto.Search)
                                                     || x.NameAr.Contains(request.requestdto.Search)
                                                     || x.NameEn.Contains(request.requestdto.Search),

                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllTransactionLevelDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    NumberOfHours = x.NumberOfHours,
                })
                .ToListAsync(cancellationToken);



            var response = new GetAllLkTransactionLevelResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetAllLkTransactionLevelResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }

}

