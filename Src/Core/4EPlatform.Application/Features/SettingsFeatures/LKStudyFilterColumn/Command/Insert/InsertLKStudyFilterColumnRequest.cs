

namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Insert
{
    public class InsertLKStudyFilterColumnRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
    }
}
