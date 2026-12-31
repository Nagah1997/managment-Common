namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Query.GetById
{
    public class GetLKTransactionTypeByIdHandler : IRequestHandler<GetLKTransactionTypeByIdQuery, Result<GetLKTransactionTypeByIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetLKTransactionTypeByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Asynchronously retrieves a transaction type by its identifier.
        /// </summary>
        /// <param name="request">The query containing the identifier of the transaction type to retrieve.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the retrieved transaction type response.</returns>
        public async Task<Result<GetLKTransactionTypeByIdResponse>> Handle(GetLKTransactionTypeByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<LKTransactionType>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                           .Select(pt => new LKTransactionTypeDto()
                           {
                               Id = pt.Id,
                               NameAr = pt.NameAr,
                               NameEn = pt.NameEn,

                           }).FirstOrDefaultAsync() ?? new LKTransactionTypeDto();



            return Result<GetLKTransactionTypeByIdResponse>
                .Success(new GetLKTransactionTypeByIdResponse() { Dto = entity },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }

}

