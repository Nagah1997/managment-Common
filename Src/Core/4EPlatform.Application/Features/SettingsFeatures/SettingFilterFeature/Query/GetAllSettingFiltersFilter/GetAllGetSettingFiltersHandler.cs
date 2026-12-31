
namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetAllGetSettingsFilter
{
    public class GetAllGetSettingsFilterHandler : IRequestHandler<GetAllGetSettingsFilterQuery, Result<GetAllGetSettingsFilterResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetAllGetSettingsFilterHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Asynchronously retrieves all setting filters along with their active columns.
        /// </summary>
        /// <param name="request">The query to retrieve setting filters.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing all retrieved setting filters.</returns>
        public async Task<Result<GetAllGetSettingsFilterResponse>> Handle(GetAllGetSettingsFilterQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<SettingFilter>().GetAllAsNoTracking(x => x.State != State.Deleted)
                .Select(x => new GetAllGetSettingsFilterDto()
                {
                    Id = x.Id,
                    SettingName = x.SettingName,
                    User = x.UserId,
                    IsActive = x.IsActive,
                    OrgType = x.OrgType,

                    Columns = x.Columns.Where(c => c.State != State.Deleted).Select(c => new GetAllGetSettingsFilterDtoColumnsDto
                    {

                        NameAr = c.NameAr,
                        NameEn = c.NameEn,
                        IsVisible = c.IsVisible,
                        Index = c.Index
                    }).ToList() ?? new List<GetAllGetSettingsFilterDtoColumnsDto>()

                }).ToList();



            return Result<GetAllGetSettingsFilterResponse>.Success(new GetAllGetSettingsFilterResponse() { GetAllGetSettingsFilterDtos = entity }, _sharedLocalizer["RetrievedSuccessfully"]);

        }
    }
}
