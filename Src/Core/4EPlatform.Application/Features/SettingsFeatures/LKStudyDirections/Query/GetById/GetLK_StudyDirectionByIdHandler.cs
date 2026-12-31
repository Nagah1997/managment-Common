

namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Query.GetById
{
    public class GetLK_StudyDirectionByIdHandler : IRequestHandler<GetLK_StudyDirectionByIdQuery, Result<GetLK_StudyDirectionByIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetLK_StudyDirectionByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Asynchronously retrieves a study direction by its identifier.
        /// </summary>
        /// <param name="request">The query containing the identifier of the study direction to retrieve.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the response with the study direction data.</returns>
        public async Task<Result<GetLK_StudyDirectionByIdResponse>> Handle(GetLK_StudyDirectionByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<LKStudyDirection>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                           .Select(pt => new LK_StudyDirectionDto()
                           {
                               Id = pt.Id,
                               NameAr = pt.NameAr,
                               NameEn = pt.NameEn,

                           }).FirstOrDefaultAsync() ?? new LK_StudyDirectionDto();


            return Result<GetLK_StudyDirectionByIdResponse>
                .Success(new GetLK_StudyDirectionByIdResponse() { Dto = entity },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
