using _4EPlatform.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetPerformance
{
    public class GetPerformanceReportHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetPerformanceReportQuery, Result<GetPerformanceReportResponse>>
    {

        /// <summary>
        /// Retrieves performance report data based on the specified query parameters.
        /// </summary>
        /// <param name="request">The query parameters for retrieving the performance report.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the performance report response.</returns>

        public async Task<Result<GetPerformanceReportResponse>> Handle(GetPerformanceReportQuery request, CancellationToken cancellationToken)
        {
            var req = request.Request;
            var pageNumber = req.PageNumber < 1 ? 1 : req.PageNumber;
            var pageSize = req.PageSize < 1 ? 10 : req.PageSize;

            await using var reader = await _unitOfWork.ExecuteStoredProcedureMultiResultAsync(
                "dbo.sp_StudyReports_Performance",
                new SqlParameter("@RoleFilter", (object?)req.RoleFilter ?? DBNull.Value),
                new SqlParameter("@SearchName", (object?)req.SearchName ?? DBNull.Value),
                new SqlParameter("@IsAggregated", req.IsAggregated),
                new SqlParameter("@PageNumber", pageNumber),
                new SqlParameter("@PageSize", pageSize));

            var kpisList = await reader.ReadNextAsync<StudyReportsOverviewKpisDto>();
            var overdue = await reader.ReadNextAsync<StudyReportsOverdueStudyDto>();
            var dueThisWeek = await reader.ReadNextAsync<StudyReportsDueThisWeekStudyDto>();
            var weeklyAchievementsList = await reader.ReadNextAsync<StudyReportsWeeklyAchievementsDto>();
            var approvedThisWeekStudies = await reader.ReadNextAsync<StudyReportsWeeklyAchievementStudyDto>();
            var classifiedOrArchivedThisWeekStudies = await reader.ReadNextAsync<StudyReportsWeeklyAchievementStudyDto>();
            var finalApprovalPendingThisWeekStudies = await reader.ReadNextAsync<StudyReportsWeeklyAchievementStudyDto>();
            var performanceAggregated = await reader.ReadNextAsync<StudyReportsEmployeePerformanceAggregatedDto>();
            var performanceByRole = await reader.ReadNextAsync<StudyReportsEmployeePerformanceByRoleDto>();

            var kpis = kpisList.FirstOrDefault();
            var weeklyAchievements = weeklyAchievementsList.FirstOrDefault();

            var totalItems = req.IsAggregated
                ? performanceAggregated.FirstOrDefault()?.TotalCount ?? 0
                : performanceByRole.FirstOrDefault()?.TotalCount ?? 0;

            var response = new GetPerformanceReportResponse
            {
                QualityIndexPercent = kpis?.QualityIndexPercent ?? 0,
                AvgCompletionDays = kpis?.AvgCompletionDays,
                CompletionRatePercent = kpis?.CompletionRatePercent ?? 0,
                ExtendedStudiesCount = kpis?.ExtendedStudiesCount ?? 0,

                OverdueStudies = overdue,
                DueThisWeekStudies = dueThisWeek,

                ApprovedThisWeek = weeklyAchievements?.ApprovedThisWeek ?? 0,
                ClassifiedOrArchivedThisWeek = weeklyAchievements?.ClassifiedOrArchivedThisWeek ?? 0,
                FinalApprovalPendingThisWeek = weeklyAchievements?.FinalApprovalPendingThisWeek ?? 0,

                ApprovedThisWeekStudies = approvedThisWeekStudies,
                ClassifiedOrArchivedThisWeekStudies = classifiedOrArchivedThisWeekStudies,
                FinalApprovalPendingThisWeekStudies = finalApprovalPendingThisWeekStudies,

                PerformanceAggregated = performanceAggregated,
                PerformanceAggregatedTotalCount = performanceAggregated.FirstOrDefault()?.TotalCount ?? 0,

                PerformanceByRole = performanceByRole,
                PerformanceByRoleTotalCount = performanceByRole.FirstOrDefault()?.TotalCount ?? 0,

                PageIndex = pageNumber,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize)
            };

            return Result<GetPerformanceReportResponse>.Success(response);
        }
    }
}
