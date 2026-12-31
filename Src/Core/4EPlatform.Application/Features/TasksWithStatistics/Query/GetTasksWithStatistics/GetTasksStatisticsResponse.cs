using _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksReport;

namespace _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksWithStatistics
{
    public class GetTasksStatisticsResponse
    {


        public mainetTasksStatistics? mainetTasksStatistics { get; set; }
        public List<GetTasksReportsDTO> tasksReports { get; set; } = new();



    }
    public class mainetTasksStatistics
    {

        public int AllTask { get; set; }
        public int CompletedTask { get; set; }
        public int ScheduledTasks { get; set; }
        public int DelayTask { get; set; }

        public decimal? CompletedTaskPercent { get; set; }
        public decimal? CompletedTaskPercentLastMonth { get; set; }
        public decimal? AllTaskPercent { get; set; }
        public decimal? CompletedTaskGrowthPercent { get; set; }
        public decimal? ScheduledTasksPercent { get; set; }
        public decimal? DelayTaskPercent { get; set; }



    }
}
