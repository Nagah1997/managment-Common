namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Query.GetById
{
    public class GetSettingFilterColumntByIdHandler : IRequestHandler<GetSettingFilterColumntByIdQuery, Result<GetSettingFilterColumnByIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetSettingFilterColumntByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Retrieves a setting filter column by its identifier.
        /// </summary>
        /// <param name="request">The query containing the identifier of the setting filter column to retrieve.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the retrieved setting filter column response.</returns>

        public async Task<Result<GetSettingFilterColumnByIdResponse>> Handle(GetSettingFilterColumntByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<SettingFilterColumn>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                           .Select(pt => new SettingFilterColumnDto()
                           {
                               Id = pt.Id,
                               NameAr = pt.NameAr,
                               NameEn = pt.NameEn,
                               Index = pt.Index,
                               IsVisible = pt.IsVisible,
                               SettingFilterId = pt.SettingFilterId

                           }).FirstOrDefaultAsync() ?? new SettingFilterColumnDto();



            return Result<GetSettingFilterColumnByIdResponse>
                .Success(new GetSettingFilterColumnByIdResponse() { Dto = entity },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }

}

