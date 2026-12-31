namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetBlogsArchiveList
{
    public class GetBlogsArchiveListQuery : IRequest<Result<GetBlogsArchiveListResponse>>
    {
        public GetBlogsArchiveListQuery(GetBlogsArchiveListRequest request)
        {
            Request = request;
        }

        public GetBlogsArchiveListRequest Request { get; set; }
    }
}
