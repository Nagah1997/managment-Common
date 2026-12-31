namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetOperational
{
    public class GetOperationalReportQuery : IRequest<Result<GetOperationalReportResponse>>
    {
        public GetOperationalReportQuery(GetOperationalReportRequest request)
        {
            Request = request;
        }

        public GetOperationalReportRequest Request { get; set; }
    }
}
