using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksReport
{
    public class GetTasksReportsHandler : IRequestHandler<GetTasksReportsQuery, Result<GetTasksReportsResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTasksReportsHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<GetTasksReportsResponse>> Handle(
            GetTasksReportsQuery request, CancellationToken cancellationToken)
        {
            var req = request.Request;

            var pageSize = req.PageSize <= 0 ? 10 : req.PageSize;
            var pageIndex = req.PageIndex <= 0 ? 1 : req.PageIndex;

            await using var reader = await _unitOfWork.ExecuteStoredProcedureMultiResultAsync(
                "dbo.GetTasksReport",
                P("@PageSize", pageSize),
                P("@PageIndex", pageIndex),
                 new SqlParameter("@Search",string.IsNullOrWhiteSpace(request.Request.Search) ? (object)DBNull.Value : request.Request.Search),
                P("@ReceivedDateFrom", req.fromDate),
                P("@ReceivedDateTo", req.toDate),
                P("@TaskTypeId", req.taskTypeId),
                P("@TaskCaseIds", ToJson(req.caseIds)),
                P("@AssignedUserIds", ToJson(req.userIds)),
                P("@Statuses", ToJson(req.taskStatus))  );

            var tasks = (await reader.ReadNextAsync<GetTasksReportsDTO>()).ToList();
           
            var first = tasks.FirstOrDefault();

            var response = new GetTasksReportsResponse
            {
                tasksReports = tasks,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalItems = first?.TotalRecords ?? 0,
                TotalPages = first?.TotalPages ?? 0
            };

            return Result<GetTasksReportsResponse>.Success(response);
        }

        // null -> DBNull عشان الباراميتر ميتشالش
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