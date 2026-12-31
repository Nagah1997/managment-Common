namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsMetricComparisonDto
    {
        public string MetricKey { get; set; } = string.Empty;
        public double Period1Value { get; set; }
        public double Period2Value { get; set; }
        public decimal? PercentChange { get; set; }
    }
}
