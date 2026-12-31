namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsSecretLevelDurationDto
    {
        public Guid SecretLevelId { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public double? AvgActualDurationDays { get; set; }
        public int StudiesCount { get; set; }
    }
}
