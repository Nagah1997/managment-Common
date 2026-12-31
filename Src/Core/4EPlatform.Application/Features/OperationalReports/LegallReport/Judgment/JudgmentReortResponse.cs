using _4EPlatForm.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Judgment
{
    public class JudgmentReortResponse
    {
        public List<JudgmentListDto> judgmentLists { get; set; } = new List<JudgmentListDto>();
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public JudgmentStatisticsDto judgmentStatistics { get; set; } = new JudgmentStatisticsDto();
    }
}
