namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class OperationalReportStatisticsDto
    {
        public int TasksInProgress { get; set; }
        public int TasksCompleted { get; set; }
        public int TotalJudgments { get; set; }
        public decimal CompletionPercentage { get; set; }
    }
}
