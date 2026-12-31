namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Query.GetById
{
    public class LK_TemplateDraftDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string? DescriptionAr { get; set; }

        public string? DescriptionEn { get; set; }
        public StudyType studyType { get; set; }
    }
}
