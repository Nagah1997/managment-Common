namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Query.GetById
{
    public class SettingFilterColumnDto
    {
        public Guid Id { get; set; }

        public Guid SettingFilterId { get; set; }
        public bool IsVisible { get; set; }
        public int Index { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }
}
