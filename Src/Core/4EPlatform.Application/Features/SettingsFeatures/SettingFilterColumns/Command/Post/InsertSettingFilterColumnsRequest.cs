

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Command.Post
{
    public class InsertSettingFilterColumnRequest
    {
        public Guid SettingFilterId { get; set; }
        public bool IsVisible { get; set; }
        public int Index { get; set; }
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }

    }
}
