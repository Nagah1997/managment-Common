namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsWeeklyAchievementStudyDto
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string? Title { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int StudyStatus { get; set; }
    }
}
