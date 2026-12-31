namespace _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksReport
{
    public class GetTasksReportsRequest
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string? Search { get; set; }
        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }
        public Guid? taskTypeId { get; set; }
        public List<Guid>? caseIds { get; set; }
        public List<Guid>? userIds { get; set; }
        public List<int>? taskStatus { get; set; }
    }
}
