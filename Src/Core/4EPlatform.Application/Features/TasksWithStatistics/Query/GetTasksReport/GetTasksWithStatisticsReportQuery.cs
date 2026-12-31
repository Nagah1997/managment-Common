namespace _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksReport
{
    public class GetTasksWithStatisticsReportQuery : IRequest<Result<GetTasksWithStatisticsReportResponse>>
    {
        public GetTasksWithStatisticsReportQuery(GetTasksWithStatisticsReportRequest request)
        {
            Request = request;
        }

        public GetTasksWithStatisticsReportRequest Request { get; set; }
    }

}

