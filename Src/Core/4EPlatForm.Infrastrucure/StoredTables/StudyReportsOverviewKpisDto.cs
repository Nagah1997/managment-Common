namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsOverviewKpisDto
    {
        public int TotalStudies { get; set; }
        public decimal QualityIndexPercent { get; set; }
        public double? AvgCompletionDays { get; set; }
        public decimal CompletionRatePercent { get; set; }
        public int ExtendedStudiesCount { get; set; }
    }
}
