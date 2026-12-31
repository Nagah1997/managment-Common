using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetAllGetSettingsFilter;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetSettingFilterById;

namespace __4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetSettingFilterById
{
    public class GetSettingFilterByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<GetSettingFilterByIdQuery, Result<GetSettingFilterByIdResponse>>
    {

        /// <summary>
        /// Retrieves a setting filter by its identifier, including its columns, if not marked as deleted.  
        /// </summary>
        /// <param name="request">The query containing the identifier of the setting filter to retrieve.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the retrieved setting filter response.</returns>

        public async Task<Result<GetSettingFilterByIdResponse>> Handle(GetSettingFilterByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<SettingFilter>().GetAllAsTracking(x => x.Id == request.Id && x.State != State.Deleted).Include(x => x.Columns)
                .Select(x => new GetSettingFilterByIdDto()
                {
                    Id = x.Id,
                    SettingName = x.SettingName,
                    IsActive = x.IsActive,
                    OrgType = x.OrgType,

                    Columns = x.Columns.Where(c => c.State != State.Deleted).Select(c => new GetAllGetSettingsFilterDtoColumnsDto
                    {
                        Id = c.Id,
                        NameAr = c.NameAr,
                        NameEn = c.NameEn,
                        IsVisible = c.IsVisible,
                        Index = c.Index
                    }).ToList() ?? new List<GetAllGetSettingsFilterDtoColumnsDto>()
                }).FirstOrDefault() ?? new GetSettingFilterByIdDto();



            return Result<GetSettingFilterByIdResponse>.Success(new GetSettingFilterByIdResponse() { GetSettingFilterByIdDto = entity }, _sharedLocalizer["RetrievedSuccessfully"]);

        }
    }
}
