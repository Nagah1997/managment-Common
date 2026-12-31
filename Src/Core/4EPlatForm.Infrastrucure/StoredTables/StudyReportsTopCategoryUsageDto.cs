namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsTopCategoryUsageDto
    {
        public Guid CategoryId { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public DateTime MonthStart { get; set; }
        public int UsageCount { get; set; }
    }
}
