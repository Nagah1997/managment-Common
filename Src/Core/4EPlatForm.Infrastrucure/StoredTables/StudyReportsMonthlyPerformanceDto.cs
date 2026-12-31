namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsMonthlyPerformanceDto
    {
        public int ApprovalYear { get; set; }
        public int ApprovalMonth { get; set; }
        public int ApprovedFirstTimeCount { get; set; }
        public int ApprovedAfterReturnCount { get; set; }
    }
}
