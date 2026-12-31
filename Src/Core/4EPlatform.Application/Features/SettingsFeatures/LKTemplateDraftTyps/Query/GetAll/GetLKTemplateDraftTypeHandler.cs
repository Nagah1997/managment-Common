namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Query.GetAll
{
    public class GetLKTemplateDraftTypeHandler : IRequestHandler<GetLKTemplateDraftTypeQuery, Result<GetAllLkTemplateDraftTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetLKTemplateDraftTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Asynchronously retrieves a paginated list of template draft types, optionally filtered by study type.
        /// </summary>
        /// <param name="request">The query containing filtering and pagination parameters.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the paginated list of template draft types.</returns>
        public async Task<Result<GetAllLkTemplateDraftTypeResponse>> Handle(GetLKTemplateDraftTypeQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<TemplateDraftType, bool>> filter = x => true;

            if (request.requestdto.StudyType != null)
            {
                filter = x => x.studyType == request.requestdto.StudyType;
            }



            var list = await _unitOfWork.Repository<TemplateDraftType>()
                .GetAllAsNoTracking(filter,
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).OrderByDescending(x => x.CreatedOn)




                .Select(x => new GetAllTemplateDraftTypeDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    DescriptionAr = x.DescriptionAr,
                    DescriptionEn = x.DescriptionEn,
                    studyType = x.studyType,
                    CreateOn = x.CreatedOn

                })
                .ToListAsync(cancellationToken);




            var response = new GetAllLkTemplateDraftTypeResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetAllLkTemplateDraftTypeResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }
}
