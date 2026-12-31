namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsOperationalKpisDto
    {
        public int TotalStudies { get; set; }
        public int InProgressCount { get; set; }
        public int ApprovedWithoutReturnCount { get; set; }
        public int ReturnedStudiesCount { get; set; }
    }
}
