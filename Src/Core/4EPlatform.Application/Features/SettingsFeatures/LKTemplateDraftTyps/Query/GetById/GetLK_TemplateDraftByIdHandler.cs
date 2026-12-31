namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Query.GetById
{
    public class GetLK_TemplateDraftByIdHandler : IRequestHandler<GetLK_TemplateDraftByIdQuery, Result<GetLK_TemplateDraftByIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetLK_TemplateDraftByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Asynchronously retrieves a template draft type by its unique identifier.
        /// </summary>
        /// <param name="request">The query containing the template draft type ID.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the template draft type details.</returns>
        public async Task<Result<GetLK_TemplateDraftByIdResponse>> Handle(GetLK_TemplateDraftByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<TemplateDraftType>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                           .Select(pt => new LK_TemplateDraftDto()
                           {
                               Id = pt.Id,
                               NameAr = pt.NameAr,
                               NameEn = pt.NameEn,
                               DescriptionAr = pt.DescriptionAr,
                               DescriptionEn = pt.DescriptionEn,
                               studyType = pt.studyType

                           }).FirstOrDefaultAsync() ?? new LK_TemplateDraftDto();



            return Result<GetLK_TemplateDraftByIdResponse>
                .Success(new GetLK_TemplateDraftByIdResponse() { Dto = entity },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}


