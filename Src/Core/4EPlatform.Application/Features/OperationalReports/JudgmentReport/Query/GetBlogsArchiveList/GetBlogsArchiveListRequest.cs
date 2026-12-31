namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetBlogsArchiveList
{
    public class GetBlogsArchiveListRequest
    {
        public string? Search { get; set; }
        public JudgmentBlogType? BlogType { get; set; }  
        public JudgmentStageType? StageType { get; set; }  // فلتر المرحلة
        public Guid? TeamMemberId { get; set; }     // فلتر الفريق
        public List<Guid>? BlogIds { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
