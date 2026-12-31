using _4EPlatForm.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.ExecutionCases
{
    public class ExecutionReportResponse
    {
        public List<ExecutionListDto> executionListDtos { get; set; } = new List<ExecutionListDto>();
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public ExecutionStatisticsDto statisticsDto { get; set; } = new ExecutionStatisticsDto();
    }
}
