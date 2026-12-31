namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetOperational
{
    public class GetOperationalReportRequest
    {
        public int? RoleFilter { get; set; }   // دارس, مشارك,معتمد
        public string? SearchName { get; set; }

        public bool IsAggregated { get; set; } = true; //احصئيات مجمعو او منفصلة

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
