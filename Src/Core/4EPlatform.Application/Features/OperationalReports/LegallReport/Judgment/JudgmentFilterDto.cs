using _4EPlatform.Application.Features.OperationalReports.LegallReport.Session;
using _4EPlatForm.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Judgment
{
    public class JudgmentFilterDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string ? Search { get; set; }
        public string? JudgmentNumber { get; set; }

        public List<Guid>? PleadingStageIds { get; set; }
        public bool? IsClaimed { get; set; }
        public List<CaseResult>? CaseResults { get; set; }
        public List<Guid>? RegulatoryDurationIds { get; set; }
        public DateTime? ReceivedFromDate { get; set; }
        public DateTime? ReceivedToDate { get; set; }
        public List<Guid>? LitigantIds { get; set; }
        public List<Guid>? UserIds { get; set; }
        public List<Guid>? LKLawsuitTypeId { get; set; }          // نوع الدعوة

    }
}
