using _4EPlatform.Domain.View;
using _4EPlatForm.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.CaseNewsPaper
{
    public class CaseNewsPaperResponse
    {
        public List<CaseNewsPaperDto> CaseNewsPaper{ get; set; } = new List<CaseNewsPaperDto>();
      
        public CaseNewsPaperStatisticsDto CaseNewsPaperStatistics { get; set; } = new CaseNewsPaperStatisticsDto();    
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }
}
