

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Put
{
    public class EditSettingFilterRequestDto
    {
        [PreventInjection]
        public string? SettingName { get; set; }
        public bool IsActive { get; set; }
        public SettingFilterContext SettingFilterContext { get; set; }
        public Guid UserId { get; set; }
        public List<EditSettingFilterColumnsDto> Columns { get; set; }
    }
    public class EditSettingFilterColumnsDto
    {
        public bool IsVisible { get; set; }
        public int Index { get; set; }
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
    }
}
