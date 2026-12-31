using _4EPlatForm.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetBlogsArchiveList
{
    public class BlogArchiveItemDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public int BlogType { get; set; }
        public int JudgmentCount { get; set; }
        public int PublishType { get; set; }
        public DateTime PublishDate { get; set; }
        public DateTime PeriodStartDate { get; set; }
        public DateTime? PeriodEndDate { get; set; }
        public List<JudgmentReportStageTeamDto> StageTeams { get; set; } = new();
    }
}
