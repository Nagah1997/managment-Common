namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetCumulative
{
    public class GetCumulativeReportQuery : IRequest<Result<GetCumulativeReportResponse>>
    {
        public GetCumulativeReportQuery(GetCumulativeReportRequest request)
        {
            Request = request;
        }

        public GetCumulativeReportRequest Request { get; set; }
    }
}
