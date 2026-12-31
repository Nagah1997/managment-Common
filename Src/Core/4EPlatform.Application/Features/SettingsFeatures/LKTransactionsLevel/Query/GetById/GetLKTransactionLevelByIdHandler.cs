namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetById
{
    public class GetLKTransactionLevelByIdHandler : IRequestHandler<GetLKTransactionLevelByIdQuery, Result<GetLKTransactionLevelByIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetLKTransactionLevelByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Asynchronously retrieves a transaction level by its identifier.
        /// </summary>
        /// <param name="request">The query containing the identifier of the transaction level to retrieve.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the response with the transaction level data.</returns>
        public async Task<Result<GetLKTransactionLevelByIdResponse>> Handle(GetLKTransactionLevelByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<LKTransactionLevel>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                           .Select(pt => new LKTransactionLevelDto()
                           {
                               Id = pt.Id,
                               NameAr = pt.NameAr,
                               NameEn = pt.NameEn,
                               NumberOfHours = pt.NumberOfHours,

                           }).FirstOrDefaultAsync() ?? new LKTransactionLevelDto();



            return Result<GetLKTransactionLevelByIdResponse>
                .Success(new GetLKTransactionLevelByIdResponse() { Dto = entity },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}

