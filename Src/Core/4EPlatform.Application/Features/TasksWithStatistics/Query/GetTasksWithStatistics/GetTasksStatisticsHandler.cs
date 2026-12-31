using _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksReport;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksWithStatistics
{
    public class GetTasksStatisticsHandler : IRequestHandler<GetTasksStatisticsQuery, Result<GetTasksStatisticsResponse>>

    {
        private readonly IUnitOfWork _unitOfWork;
        public GetTasksStatisticsHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        /// <summary>
        /// Handles the retrieval of task statistics and reports based on the specified query parameters.
        /// </summary>
        /// <param name="request">The query containing parameters for filtering and paging task statistics.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the task statistics response.</returns>

        public async Task<Result<GetTasksStatisticsResponse>> Handle(GetTasksStatisticsQuery request, CancellationToken cancellationToken)
        {
            var req = request.Request;

            var pageSize = req.PageSize <= 0 ? 10 : req.PageSize;
            var pageIndex = req.PageIndex <= 0 ? 1 : req.PageIndex;

            await using var readerTaskReport = await _unitOfWork.ExecuteStoredProcedureMultiResultAsync(
                "dbo.GetTasksReport",
                P("@PageSize", pageSize),
                P("@PageIndex", pageIndex),
                P("@ReceivedDateFrom", req.ReceivedDateFrom),
                P("@ReceivedDateTo", req.ReceivedDateTo),
                P("@TaskTypeId", req.TaskTypes),
                P("@TaskCaseIds", ToJson(req.TaskCaseIds)),
                P("@AssignedUserIds", ToJson(req.TaskAssignmentId)),
                P("@Statuses", ToJson(req.Status)));

            

            await using var readerMainStatistic =
             await _unitOfWork.ExecuteStoredProcedureMultiResultAsync(
            "dbo.GetTasksStatistics");


            var tasksReportsdata = await readerTaskReport.ReadNextAsync<GetTasksReportsDTO>();
            var taskmainStatistics = (await readerMainStatistic.ReadNextAsync<mainetTasksStatistics>()).FirstOrDefault() ?? new mainetTasksStatistics();


            var response = new GetTasksStatisticsResponse
            {
                mainetTasksStatistics = taskmainStatistics,
                tasksReports = tasksReportsdata
            };

            return Result<GetTasksStatisticsResponse>.Success(response);
        }
        private static SqlParameter P(string name, object? value)
            => new SqlParameter(name, value ?? DBNull.Value);

        // قائمة فاضية أو null -> null (يعني مفيش فلتر)
        private static string? ToJson<T>(IEnumerable<T>? list)
        {
            if (list is null) return null;
            var items = list.ToList();
            return items.Count > 0 ? JsonSerializer.Serialize(items) : null;
        }
    }

}

