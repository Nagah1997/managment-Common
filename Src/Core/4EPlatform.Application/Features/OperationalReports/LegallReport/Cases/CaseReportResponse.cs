using _4EPlatform.Domain.View;
using _4EPlatForm.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Cases
{
    public class CaseReportResponse
    {
        public List<CaseReportReportDto> Cases { get; set; } = new List<CaseReportReportDto>();
        public CaseStatisticsDto CaseStatistics { get; set; } = new CaseStatisticsDto();    
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }
}
