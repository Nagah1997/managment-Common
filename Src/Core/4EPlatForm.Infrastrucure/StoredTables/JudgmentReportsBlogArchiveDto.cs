namespace _4EPlatForm.Infrastrucure.StoredTables
{
    public class JudgmentReportsBlogArchiveDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public int BlogType { get; set; }
        public int JudgmentCount { get; set; }
        public int PublishType { get; set; }
        public DateTime PublishDate { get; set; }
        public DateTime PeriodStartDate { get; set; }
        public DateTime? PeriodEndDate { get; set; }
        public string? StageTeamsJson { get; set; }
        public int TotalCount { get; set; }
    }
}
