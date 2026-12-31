namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsEmployeePerformanceAggregatedDto
    {
        public Guid UserId { get; set; }
        public string? FullName { get; set; }
        public string? UserName { get; set; }
        public string? ImageUrl { get; set; }
        public int CompletedStudiesCount { get; set; }
        public int OverdueStudiesCount { get; set; }
        public decimal FirstTimeApprovalRatePercent { get; set; }
        public decimal CurrentWorkload { get; set; }
        public int HasStudyRole { get; set; }
        public int HasParticipantRole { get; set; }
        public int HasCertifiedRole { get; set; }
        public int TotalCount { get; set; }
    }
}
