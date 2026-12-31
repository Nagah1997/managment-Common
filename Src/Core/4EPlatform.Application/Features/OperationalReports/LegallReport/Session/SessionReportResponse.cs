using _4EPlatForm.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Session
{
    public class SessionReportResponse
    {
        public List<SessionListDto> Sessions { get; set; } = new List<SessionListDto>();
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public SessionStatisticsDto SessionStatistics { get; set; } = new SessionStatisticsDto();
    }


}
