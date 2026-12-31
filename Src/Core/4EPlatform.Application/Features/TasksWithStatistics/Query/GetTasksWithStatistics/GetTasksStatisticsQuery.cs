namespace _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksWithStatistics
{
    public class GetTasksStatisticsQuery : IRequest<Result<GetTasksStatisticsResponse>>
    {
        public GetTasksStatisticsQuery(GetTasksStatisticsRequest request)
        {
            Request = request;
        }

        public GetTasksStatisticsRequest Request { get; set; }
    }

}

