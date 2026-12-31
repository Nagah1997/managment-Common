namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Query.GettAll
{
    public class GetAllByOrgTypeRequest
    {
        public OrgType OrgType { get; set; }
        public SettingFilterContext SettingFilterContext { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
