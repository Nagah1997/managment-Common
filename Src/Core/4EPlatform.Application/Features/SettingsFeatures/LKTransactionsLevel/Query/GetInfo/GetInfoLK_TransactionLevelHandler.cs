namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetInfo
{
    public class GetInfoLK_TransactionLevelHandler : IRequestHandler<GetInfoLK_TransactionLevelQuery, Result<GetInfoLK_TransactionLevelResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> localizer;

        public GetInfoLK_TransactionLevelHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> localizer)
        {
            this.unitOfWork = unitOfWork;
            this.localizer = localizer;
        }

        /// <summary>
        /// Retrieves information about transaction levels, including the last update date and total number of elements.
        /// </summary>
        /// <param name="request">The query containing the transaction level information request.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The result containing transaction level information.</returns>


        public async Task<Result<GetInfoLK_TransactionLevelResponse>> Handle(GetInfoLK_TransactionLevelQuery request, CancellationToken cancellationToken)
        {
            var TransactionLevel = unitOfWork.Repository<LKTransactionLevel>().GetAllNoTracking().OrderByDescending(x => x.UpdatedOn);


            var response = new GetInfoLK_TransactionLevelResponse()
            {
                LastUpdate = TransactionLevel.FirstOrDefault()?.UpdatedOn ?? default(DateTime),
                ElementsCount = TransactionLevel.Count()
            };

            return Result<GetInfoLK_TransactionLevelResponse>.Success(response, localizer["RetrievedSuccessfully"]);

        }
    }
}
