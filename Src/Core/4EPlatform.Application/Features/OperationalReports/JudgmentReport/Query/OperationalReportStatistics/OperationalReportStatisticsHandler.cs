using _4EPlatform.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;

namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.OperationalReportStatistics
{
    public class OperationalReportStatisticsHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<OperationalReportStatisticsQuery, Result<OperationalReportStatisticsResponse>>
    {

        /// <summary>
        /// Handles the operational report statistics query and returns the corresponding statistics response.
        /// </summary>
        /// <param name="request">The query containing parameters for retrieving operational report statistics.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result with the operational report statistics
        /// response.</returns>

        public async Task<Result<OperationalReportStatisticsResponse>> Handle(OperationalReportStatisticsQuery request, CancellationToken cancellationToken)
        {
            // "الكل" في الفرونت معناها مفيش فلتر أصلاً - يعني القيمة متبعتش خالص (null)
            var blogIds = request.BlogIds != null && request.BlogIds.Any()
                ? string.Join(",", request.BlogIds)
                : null;

            var result = await _unitOfWork
            .ExecuteStoredProcedureAsync<OperationalReportStatisticsDto>(
                "dbo.usp_GetJudgmentTasksDashboard",
                new SqlParameter("@BlogType", (object?)(int?)request.BlogType ?? DBNull.Value),
                new SqlParameter("@BlogIds", (object?)blogIds ?? DBNull.Value),
                new SqlParameter("@StageType", (object?)(int?)request.StageType ?? DBNull.Value)
            );

            var dashboard = result.FirstOrDefault();

            var response = new OperationalReportStatisticsResponse
            {
                CompletionPercentage = dashboard?.CompletionPercentage ?? 0,
                TasksCompleted = dashboard?.TasksCompleted ?? 0,
                TasksInProgress = dashboard?.TasksInProgress ?? 0,
                TotalJudgments = dashboard?.TotalJudgments ?? 0,
            };

            return Result<OperationalReportStatisticsResponse>
                .Success(response);
        }
    }
}
