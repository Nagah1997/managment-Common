namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetAnalytical
{
    public class ExclusionCriterionItemDto
    {
        public Guid StandardId { get; set; }
        public string? Description { get; set; }
        public int CaseCount { get; set; }
        public decimal Percentage { get; set; }
    }
}
