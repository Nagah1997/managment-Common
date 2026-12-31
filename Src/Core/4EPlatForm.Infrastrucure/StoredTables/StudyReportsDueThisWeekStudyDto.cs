namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsDueThisWeekStudyDto
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string? Title { get; set; }
        public DateTime TargetDate { get; set; }
        public int StudyStatus { get; set; }
    }
}
