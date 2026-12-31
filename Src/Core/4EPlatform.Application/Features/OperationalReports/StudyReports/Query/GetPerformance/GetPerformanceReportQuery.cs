namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetPerformance
{
    public class GetPerformanceReportQuery : IRequest<Result<GetPerformanceReportResponse>>
    {
        public GetPerformanceReportQuery(GetPerformanceReportRequest request)
        {
            Request = request;
        }

        public GetPerformanceReportRequest Request { get; set; }
    }
}
