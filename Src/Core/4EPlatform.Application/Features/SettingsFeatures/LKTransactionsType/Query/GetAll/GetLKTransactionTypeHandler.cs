namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Query.GetAll
{
    public class GetLKTransactionTypeHandler : IRequestHandler<GetLKTransactionTypeQuery, Result<GetAllLkTransactionTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetLKTransactionTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }
        /// <summary>
        /// Retrieves a paginated list of transaction types based on the specified query.
        /// </summary>
        /// <param name="request">The query containing pagination and filter criteria for transaction types.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the paginated list of transaction types and pagination metadata.</returns>
        public async Task<Result<GetAllLkTransactionTypeResponse>> Handle(GetLKTransactionTypeQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<LKTransactionType>()
                .GetAllAsNoTracking(
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllTransactionTypeDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,

                })
                .ToListAsync(cancellationToken);



            var response = new GetAllLkTransactionTypeResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetAllLkTransactionTypeResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }

}
