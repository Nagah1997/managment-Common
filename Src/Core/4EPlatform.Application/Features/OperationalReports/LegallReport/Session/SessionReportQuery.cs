using _4EPlatform.Application.Features.OperationalReports.LegallReport.Cases;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Session
{
    public class SessionReportQuery : SessionFilterDto, IRequest<Result<SessionReportResponse>>
    {
    }
}