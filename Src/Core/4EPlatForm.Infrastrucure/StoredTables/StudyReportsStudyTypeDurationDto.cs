namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsStudyTypeDurationDto
    {
        public int StudyType { get; set; }
        public double? AvgTargetDurationDays { get; set; }
        public double? AvgActualDurationDays { get; set; }
        public int StudiesCount { get; set; }
    }
}
