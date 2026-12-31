namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Query.GetAll
{
    public class GetLK_ProjectHandler : IRequestHandler<GetLK_ProjectQuery, Result<GetAllProjectResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetLK_ProjectHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves a paginated list of projects matching the specified search criteria.
        /// </summary>
        /// <param name="request">The query containing search and pagination parameters.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the list of projects and pagination details.</returns>
        public async Task<Result<GetAllProjectResponse>> Handle(GetLK_ProjectQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<LKProject>()
                .GetAllAsNoTracking(x => string.IsNullOrWhiteSpace(request.requestdto.Search)
                                                     || x.TitleAr.Contains(request.requestdto.Search) || x.TitleEn.Contains(request.requestdto.Search),
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllProjectDto()
                {
                    Id = x.Id,
                    TitleAr = x.TitleAr,
                    DesciptionAr = x.DesciptionAr,
                    TitleEn = x.TitleEn,
                    DesciptionEn = x.DesciptionEn,
                    CreateOn = x.CreatedOn,
                    IsSeed = x.IsSeed
                })
                .ToListAsync(cancellationToken);




            var response = new GetAllProjectResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetAllProjectResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
