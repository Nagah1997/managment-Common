namespace _4EPlatform.Domain.Models.LookUp
{
    public class TemplateDraftType : AuditEntity<Guid>
    {

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string? DescriptionAr { get; set; }

        public string? DescriptionEn { get; set; }
        public StudyType studyType { get; set; }


    }
}
