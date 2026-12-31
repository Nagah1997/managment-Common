namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetPerformance
{
    public class GetPerformanceReportRequest
    {
        public int? RoleFilter { get; set; }   // دارس, مشارك, معتمد
        public string? SearchName { get; set; }

        public bool IsAggregated { get; set; } = true; // إحصائيات مجمعة أو منفصلة بالدور

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
