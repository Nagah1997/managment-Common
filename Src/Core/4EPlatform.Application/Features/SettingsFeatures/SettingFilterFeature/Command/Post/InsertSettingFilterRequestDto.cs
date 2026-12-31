using _4EPlatform.Application.Helpers;

using Microsoft.AspNetCore.Mvc;

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Post
{
    public class InsertSettingFilterRequestDto
    {
        [PreventInjection]
        [PreventInjectionScript]
        [PreventInjectionCSV]

        public string? SettingName { get; set; }
        public bool IsActive { get; set; }
        public OrgType OrgType { get; set; }
        public SettingFilterContext SettingFilterContext { get; set; }
        public List<InsertSettingFilterColumnsDto> Columns { get; set; } = new();
    }

}
