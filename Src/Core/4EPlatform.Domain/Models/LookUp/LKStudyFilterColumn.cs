namespace _4EPlatform.Domain.Models.LookUp
{
    public class LKStudyFilterColumn : AuditEntity<Guid>
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
    }
}
