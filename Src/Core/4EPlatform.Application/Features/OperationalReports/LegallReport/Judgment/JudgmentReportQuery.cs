using _4EPlatform.Application.Features.OperationalReports.LegallReport.Session;
using _4EPlatForm.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Judgment
{
    public class JudgmentReportQuery : JudgmentFilterDto, IRequest<Result<JudgmentReortResponse>>
    {
    }

}
