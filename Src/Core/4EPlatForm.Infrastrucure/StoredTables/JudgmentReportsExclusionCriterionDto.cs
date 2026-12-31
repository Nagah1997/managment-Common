namespace _4EPlatForm.Infrastrucure.StoredTables
{
    public class JudgmentReportsExclusionCriterionDto
    {
        public Guid StandardId { get; set; }
        public string? Description { get; set; }
        public int CaseCount { get; set; }
        public decimal Percentage { get; set; }
    }
}
