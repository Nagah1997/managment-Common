namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Query.GetInfo
{
    public class GetInfoLK_SecretLevelHandler : IRequestHandler<GetInfoLK_SecretLevelQuery, Result<GetInfoLK_SecretLevelResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> localizer;

        public GetInfoLK_SecretLevelHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> localizer)
        {
            this.unitOfWork = unitOfWork;
            this.localizer = localizer;
        }

        /// <summary>
        /// Asynchronously retrieves secret level information and the timestamp of the most recent update.
        /// </summary>
        /// <param name="request">The query containing parameters for retrieving secret level information.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the response with secret level information and a success message.</returns>
        public async Task<Result<GetInfoLK_SecretLevelResponse>> Handle(GetInfoLK_SecretLevelQuery request, CancellationToken cancellationToken)
        {
            var SecretLevels = unitOfWork.Repository<LKSecretLevel>().GetAllNoTracking().OrderByDescending(x => x.UpdatedOn);


            var response = new GetInfoLK_SecretLevelResponse()
            {
                LastUpdate = SecretLevels.FirstOrDefault()?.UpdatedOn ?? default(DateTime),
                ElementsCount = SecretLevels.Count()
            };

            return Result<GetInfoLK_SecretLevelResponse>.Success(response, localizer["RetrievedSuccessfully"]);

        }
    }
}
