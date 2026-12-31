namespace _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksReport
{
    public class GetTasksReportsQuery : IRequest<Result<GetTasksReportsResponse>>
    {
        public GetTasksReportsQuery(GetTasksReportsRequest request)
        {
            Request = request;
        }

        public GetTasksReportsRequest Request { get; set; }
    }

}

