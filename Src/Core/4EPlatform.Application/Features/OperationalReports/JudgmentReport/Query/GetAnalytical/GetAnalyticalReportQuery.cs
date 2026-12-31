namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetAnalytical
{
    public class GetAnalyticalReportQuery : IRequest<Result<GetAnalyticalReportResponse>>
    {
        public GetAnalyticalReportQuery(GetAnalyticalReportRequest request)
        {
            Request = request;
        }

        public GetAnalyticalReportRequest Request { get; set; }
    }
}
