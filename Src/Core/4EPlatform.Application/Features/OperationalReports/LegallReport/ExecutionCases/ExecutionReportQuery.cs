using _4EPlatform.Application.Features.OperationalReports.LegallReport.Session;
using _4EPlatForm.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.ExecutionCases
{
    public class ExecutionReportQuery : ExecutionFilterDto, IRequest<Result<ExecutionReportResponse>>
    {
    }

}
