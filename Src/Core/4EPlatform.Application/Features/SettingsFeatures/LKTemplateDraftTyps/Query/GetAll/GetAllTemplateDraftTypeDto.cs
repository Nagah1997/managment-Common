namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Query.GetAll
{
    public class GetAllTemplateDraftTypeDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string? DescriptionAr { get; set; }

        public string? DescriptionEn { get; set; }
        public StudyType studyType { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
