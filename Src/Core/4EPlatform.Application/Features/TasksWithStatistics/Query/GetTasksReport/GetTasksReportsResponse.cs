namespace _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksReport
{
    public class GetTasksReportsResponse : ResponsePagination
    {
        public List<GetTasksReportsDTO> tasksReports { get; set; } = new();

    }
}
