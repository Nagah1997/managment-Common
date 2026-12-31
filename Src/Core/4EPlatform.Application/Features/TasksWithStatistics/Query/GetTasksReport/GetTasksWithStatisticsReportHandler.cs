using Microsoft.Data.SqlClient;

namespace _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksReport
{
    public class GetTasksWithStatisticsReportHandler : IRequestHandler<GetTasksWithStatisticsReportQuery, Result<GetTasksWithStatisticsReportResponse>>

    {
        private readonly IUnitOfWork _unitOfWork;
        public GetTasksWithStatisticsReportHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Asynchronously retrieves tasks with statistics report using a stored procedure with pagination parameters.
        /// </summary>
        /// <param name="request">The query containing pagination parameters for the tasks report.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the tasks statistics report.</returns>
        public async Task<Result<GetTasksWithStatisticsReportResponse>> Handle(GetTasksWithStatisticsReportQuery request, CancellationToken cancellationToken)
        {
            var req = request.Request;

            await using var reader = await _unitOfWork.ExecuteStoredProcedureMultiResultAsync(
                "dbo.GetTasksReport",
                new SqlParameter("@PageSize", req.PageSize),
                new SqlParameter("@PageIndex", req.PageIndex));

            var tasksReportsdata = await reader.ReadNextAsync<GetTasksWithStatisticsReportDTO>();


            var response = new GetTasksWithStatisticsReportResponse
            {
                tasksReports = tasksReportsdata
            };

            return Result<GetTasksWithStatisticsReportResponse>.Success(response);
        }
    }

}

