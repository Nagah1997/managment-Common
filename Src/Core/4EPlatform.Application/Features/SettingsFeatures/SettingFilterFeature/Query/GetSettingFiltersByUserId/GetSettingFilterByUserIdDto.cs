
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetAllGetSettingsFilter;

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetSettingFilterByUserId
{
    public class GetSettingFilterByUserIdDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? SettingName { get; set; }
        public bool IsActive { get; set; }
        public OrgType OrgType { get; set; }
        public bool? IsSeed { get; set; }

        public ICollection<GetAllGetSettingsFilterDtoColumnsDto> Columns { get; set; } = new HashSet<GetAllGetSettingsFilterDtoColumnsDto>();

    }
}
