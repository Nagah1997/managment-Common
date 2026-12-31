namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsEmployeeWorkloadByRoleDto
    {
        public Guid UserId { get; set; }
        public string? FullName { get; set; }
        public string? UserName { get; set; }
        public string? ImageUrl { get; set; }
        public int TeamMemberType { get; set; }
        public int StudiesCount { get; set; }
        public decimal Workload { get; set; }
        public decimal AvgGroupWorkload { get; set; }
        public int TotalCount { get; set; }
    }
}
