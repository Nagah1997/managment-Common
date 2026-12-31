namespace _4EPlatform.Application.Features.OperationalReports
{
    public class ParticipationsReportQueryBase
    {
        public string? Search { get; set; }
        public List<Guid>? RefrencIds { get; set; } = new List<Guid>();
        public DateTime? FromCreatedDate { get; set; }
        public DateTime? ToCreatedDate { get; set; }
        public List<Guid>? ShareCreators { get; set; } = new List<Guid>();
        public List<Guid>? Orgs { get; set; } = new List<Guid>();
        public List<int>? ShareStatus { get; set; } = new List<int>();
        public bool? IsReminded { get; set; }
        public bool? IsCompletionRequested { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
