namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsStudyTypeComparisonDto
    {
        public int StudyType { get; set; }
        public int Period1Count { get; set; }
        public int Period2Count { get; set; }
        public decimal Period1Percent { get; set; }
        public decimal Period2Percent { get; set; }
        public decimal? CountPercentChange { get; set; }
    }
}
