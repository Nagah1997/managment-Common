using _4EPlatform.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetOverview
{
    public class GetStudyReportsOverviewHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetStudyReportsOverviewQuery, Result<GetStudyReportsOverviewResponse>>
    {
        /// <summary>
        /// Handles the retrieval of an overview of study reports, aggregating KPIs, overdue studies, studies due this
        /// week, weekly achievements, and monthly performance data.
        /// </summary>
        /// <param name="request">The query containing parameters for retrieving the study reports overview.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result with the study reports overview
        /// response.</returns>

        public async Task<Result<GetStudyReportsOverviewResponse>> Handle(GetStudyReportsOverviewQuery request, CancellationToken cancellationToken)
        {
            await using var reader = await _unitOfWork.ExecuteStoredProcedureMultiResultAsync("dbo.sp_StudyReports_Overview");

            var kpisList = await reader.ReadNextAsync<StudyReportsOverviewKpisDto>();
            var overdue = await reader.ReadNextAsync<StudyReportsOverdueStudyDto>();
            var dueThisWeek = await reader.ReadNextAsync<StudyReportsDueThisWeekStudyDto>();
            var weeklyAchievementsList = await reader.ReadNextAsync<StudyReportsWeeklyAchievementsDto>();
            var approvedThisWeekStudies = await reader.ReadNextAsync<StudyReportsWeeklyAchievementStudyDto>();
            var classifiedOrArchivedThisWeekStudies = await reader.ReadNextAsync<StudyReportsWeeklyAchievementStudyDto>();
            var finalApprovalPendingThisWeekStudies = await reader.ReadNextAsync<StudyReportsWeeklyAchievementStudyDto>();
            var monthlyPerformance = await reader.ReadNextAsync<StudyReportsMonthlyPerformanceDto>();

            var kpis = kpisList.FirstOrDefault();
            var weeklyAchievements = weeklyAchievementsList.FirstOrDefault();

            var response = new GetStudyReportsOverviewResponse
            {
                TotalStudies = kpis?.TotalStudies ?? 0,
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

                MonthlyPerformance = monthlyPerformance
            };

            return Result<GetStudyReportsOverviewResponse>.Success(response);
        }
    }
}
