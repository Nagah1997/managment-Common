namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Query.GetById
{
    public class GetLK_ProjectByIdHandler : IRequestHandler<GetLK_ProjectByIdQuery, Result<GetLK_ProjectByIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetLK_ProjectByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Retrieves project details by identifier.
        /// </summary>
        /// <param name="request">The query containing the project identifier.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the project details or an empty project DTO if not found.</returns>
        public async Task<Result<GetLK_ProjectByIdResponse>> Handle(GetLK_ProjectByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<LKProject>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
             .Select(pt => new LK_ProjectDto()
             {
                 Id = pt.Id,
                 TitleAr = pt.TitleAr,
                 DesciptionAr = pt.DesciptionAr,
                 TitleEn = pt.TitleEn,
                 DesciptionEn = pt.DesciptionEn,
                 CreateOn = pt.CreatedOn,
                 IsSeed = pt.IsSeed

             }).FirstOrDefaultAsync() ?? new LK_ProjectDto();



            return Result<GetLK_ProjectByIdResponse>
                .Success(new GetLK_ProjectByIdResponse() { dto = entity },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }


}

