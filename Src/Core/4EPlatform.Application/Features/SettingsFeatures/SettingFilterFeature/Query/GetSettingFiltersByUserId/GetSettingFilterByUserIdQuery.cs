

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetRisksFilterByUserId
{
    public class GetSettingFilterByUserIdQuery : IRequest<Result<GetSettingFilterByUserIdResponse>>
    {
        public Guid UserId { get; set; }
        public OrgType OrgType { get; set; }
        public bool? IsActive { get; set; }
        public SettingFilterContext SettingFilterContext { get; set; }


        public GetSettingFilterByUserIdQuery(Guid userId, OrgType orgType, SettingFilterContext settingFilterContext, bool? isActive)
        {
            UserId = userId;
            OrgType = orgType;
            SettingFilterContext = settingFilterContext;
            IsActive = isActive;
        }
    }
}
