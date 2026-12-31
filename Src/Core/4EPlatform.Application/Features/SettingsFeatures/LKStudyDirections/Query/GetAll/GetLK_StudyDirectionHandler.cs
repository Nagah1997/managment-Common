namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Query.GetAll
{
    public class GetLK_StudyDirectionHandler : IRequestHandler<GetLK_StudyDirectionQuery, Result<GetAllLkStudyDirectionResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetLK_StudyDirectionHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }
        /// <summary>
        /// Retrieves a paginated list of study directions based on the specified query.
        /// </summary>
        /// <param name="request">The query containing pagination and filter criteria.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the paginated list of study directions and pagination metadata.</returns>
        public async Task<Result<GetAllLkStudyDirectionResponse>> Handle(GetLK_StudyDirectionQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<LKStudyDirection>()
                .GetAllAsNoTracking(
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllStudyDirectionDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    CreateOn = x.CreatedOn
                })
                .ToListAsync(cancellationToken);



            var response = new GetAllLkStudyDirectionResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetAllLkStudyDirectionResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}

