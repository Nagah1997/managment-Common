
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Post;

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetAllGetSettingsFilter
{
    public class GetAllGetSettingsFilterDto
    {
        public Guid Id { get; set; }
        public Guid User { get; set; }
        public string? SettingName { get; set; }
        public bool IsActive { get; set; }
        public OrgType OrgType { get; set; }


        public ICollection<GetAllGetSettingsFilterDtoColumnsDto> Columns { get; set; } = new HashSet<GetAllGetSettingsFilterDtoColumnsDto>();

    }

    public class GetAllGetSettingsFilterDtoColumnsDto
    {
        public Guid Id { get; set; }
        public bool IsVisible { get; set; }
        public int Index { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }

}
