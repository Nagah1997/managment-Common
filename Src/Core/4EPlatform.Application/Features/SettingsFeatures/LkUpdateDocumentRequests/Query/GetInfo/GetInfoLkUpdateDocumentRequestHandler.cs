namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Query.GetInfo
{
    public class GetInfoLkUpdateDocumentRequestHandler : IRequestHandler<GetInfoLkUpdateDocumentRequestQuery, Result<GetInfoLkUpdateDocumentRequestResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> localizer;


        public GetInfoLkUpdateDocumentRequestHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> localizer)
        {
            this.unitOfWork = unitOfWork;
            this.localizer = localizer;
        }

        /// <summary>
        /// Retrieves the last update date and the total number of elements from the LkUpdateDocumentRequest repository.
        /// </summary>
        /// <param name="request">The query containing parameters for retrieving document request information.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the last update date and elements count.</returns>

        public async Task<Result<GetInfoLkUpdateDocumentRequestResponse>> Handle(GetInfoLkUpdateDocumentRequestQuery request, CancellationToken cancellationToken)
        {
            var Documents = unitOfWork.Repository<LkUpdateDocumentRequest>().GetAllNoTracking().OrderByDescending(x => x.UpdatedOn);


            var response = new GetInfoLkUpdateDocumentRequestResponse()
            {
                LastUpdate = Documents.FirstOrDefault()?.UpdatedOn ?? default(DateTime),
                ElementsCount = Documents.Count()
            };

            return Result<GetInfoLkUpdateDocumentRequestResponse>.Success(response, localizer["RetrievedSuccessfully"]);

        }
    }
}
