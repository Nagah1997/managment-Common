using _4EPlatForm.Infrastrucure.ResponseDTO;

namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetBlogsArchiveList
{
    public class GetBlogsArchiveListResponse : ResponsePagination
    {
        public List<BlogArchiveItemDto> Blogs { get; set; } = new();
    }
}
