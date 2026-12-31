namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Query.GetInfo
{
    public class GetInfoLK_LKProjectHandler : IRequestHandler<GetInfoLK_LKProjectQuery, Result<GetInfoLK_LKProjectResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> localizer;

        public GetInfoLK_LKProjectHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> localizer)
        {
            this.unitOfWork = unitOfWork;
            this.localizer = localizer;
        }

        /// <summary>
        /// Asynchronously retrieves the last update date and total count of projects from the repository.
        /// </summary>
        /// <param name="request">The query parameters for retrieving project information.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the last update date and project count.</returns>

        public async Task<Result<GetInfoLK_LKProjectResponse>> Handle(GetInfoLK_LKProjectQuery request, CancellationToken cancellationToken)
        {
            var Projects = unitOfWork.Repository<LKProject>().GetAllNoTracking().OrderByDescending(x => x.UpdatedOn);


            var response = new GetInfoLK_LKProjectResponse()
            {
                LastUpdate = Projects.FirstOrDefault()?.UpdatedOn ?? default(DateTime),
                ElementsCount = Projects.Count()
            };

            return Result<GetInfoLK_LKProjectResponse>.Success(response, localizer["RetrievedSuccessfully"]);

        }
    }
}
