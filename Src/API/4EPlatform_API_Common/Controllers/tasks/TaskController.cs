using _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksReport;
using _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksWithStatistics;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.tasks
{
    public class TaskController : BaseController

    {
        private IMediator _mediator;
        public TaskController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves statistical data related to tasks.
        /// </summary>
        /// <param name="request">The request containing parameters for fetching task statistics.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the task statistics.</returns>

        [HttpGet("TasksStatistics")]
        public async Task<Result<GetTasksStatisticsResponse>> GetAnalytical([FromQuery] GetTasksStatisticsRequest request)
         => await _mediator.Send(new GetTasksStatisticsQuery(request));

        /// <summary>
        /// Retrieves the tasks reports based on the specified filters.
        /// </summary>
        /// <param name="request">The request containing the filters and parameters for the tasks reports.</param>
        /// <returns>The tasks reports result.</returns>

        [HttpGet("TasksReports")]
        public async Task<Result<GetTasksReportsResponse>> GetTasksReport([FromQuery] GetTasksReportsRequest request)
         => await _mediator.Send(new GetTasksReportsQuery(request));


    }

}

