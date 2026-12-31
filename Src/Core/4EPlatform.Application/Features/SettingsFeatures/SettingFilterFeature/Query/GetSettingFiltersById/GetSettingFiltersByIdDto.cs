
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetAllGetSettingsFilter;

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetSettingFilterById
{
    public class GetSettingFilterByIdDto
    {
        public Guid Id { get; set; }
        public string? SettingName { get; set; }
        public bool IsActive { get; set; }
        public OrgType OrgType { get; set; }

        public ICollection<GetAllGetSettingsFilterDtoColumnsDto> Columns { get; set; } = new HashSet<GetAllGetSettingsFilterDtoColumnsDto>();

    }
}
