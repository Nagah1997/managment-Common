

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Command.Post
{
    public class InsertLK_TemplateDraftTypeRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
        [PreventInjection]
        public string? DescriptionAr { get; set; }

        [PreventInjection]
        public string? DescriptionEn { get; set; }
        public StudyType studyType { get; set; }
    }
}
