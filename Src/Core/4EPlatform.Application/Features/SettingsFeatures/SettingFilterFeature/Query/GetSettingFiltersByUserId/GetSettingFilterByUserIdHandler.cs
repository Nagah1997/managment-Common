using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetAllGetSettingsFilter;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetRisksFilterByUserId;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetSettingFilterByUserId;
namespace __4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetSettingFilterByUserId
{
    public class GetSettingFilterByUserIdHandler : IRequestHandler<GetSettingFilterByUserIdQuery, Result<GetSettingFilterByUserIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetSettingFilterByUserIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Retrieves setting filters for a specified user based on query parameters, returning either user-specific or
        /// default seed filters.
        /// </summary>
        /// <param name="request">The query containing parameters to filter setting filters by user ID, organization type, context, and
        /// activity status.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the filtered setting filters or a not found response if no filters are available.</returns>

        public async Task<Result<GetSettingFilterByUserIdResponse>> Handle(GetSettingFilterByUserIdQuery request, CancellationToken cancellationToken)
        {
            var settingFilter = _unitOfWork.Repository<SettingFilter>()
                .GetAllAsTracking(x => x.State != State.Deleted && x.OrgType == request.OrgType && x.SettingFilterContext == request.SettingFilterContext && (x.IsActive == request.IsActive || request.IsActive == null)).ToList();

            var entity = settingFilter
              .Select(x => new GetSettingFilterByUserIdDto()
              {
                  Id = x.Id,
                  UserId = x.UserId,
                  SettingName = x.SettingName,
                  IsActive = x.IsActive,
                  OrgType = x.OrgType,
                  IsSeed = x.IsSeed,
                  Columns = x.Columns.Where(c => c.State != State.Deleted).Select(c => new GetAllGetSettingsFilterDtoColumnsDto
                  {
                      Id = c.Id,
                      NameAr = c.NameAr,
                      NameEn = c.NameEn,
                      IsVisible = c.IsVisible,
                      Index = c.Index,

                  }).ToList() ?? new List<GetAllGetSettingsFilterDtoColumnsDto>()
              }).ToList();



            var entityByUserId = entity.Where(x => x.UserId == request.UserId)
               .ToList();

            if (!entityByUserId.Any() || entityByUserId == null)
            {
                if (!entity.Any() || entity == null)
                {
                    return Result<GetSettingFilterByUserIdResponse>.NotFound(null, _sharedLocalizer["NotFound"]);
                }
                else
                {
                    var response = new List<GetSettingFilterByUserIdDto>();
                    response.Add(entity?.FirstOrDefault(x => x.IsSeed == true));

                    return Result<GetSettingFilterByUserIdResponse>.Success(new GetSettingFilterByUserIdResponse() { GetSettingFilterByUserIdDtos = response }, _sharedLocalizer["RetrievedSuccessfully"]);

                }
            }

            return Result<GetSettingFilterByUserIdResponse>.Success(new GetSettingFilterByUserIdResponse() { GetSettingFilterByUserIdDtos = entityByUserId }, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
