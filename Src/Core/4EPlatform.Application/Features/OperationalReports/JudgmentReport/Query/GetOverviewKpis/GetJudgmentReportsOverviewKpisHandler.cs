using _4EPlatForm.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetOverviewKpis
{
    public class GetJudgmentReportsOverviewKpisHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetJudgmentReportsOverviewKpisQuery, Result<GetJudgmentReportsOverviewKpisResponse>>
    {
        /// <summary>
        /// Retrieves overview KPIs for judgment reports.
        /// </summary>
        /// <param name="request">The query parameters for retrieving judgment reports overview KPIs.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the overview KPIs for judgment reports.</returns>

        public async Task<Result<GetJudgmentReportsOverviewKpisResponse>> Handle(
            GetJudgmentReportsOverviewKpisQuery request,
            CancellationToken cancellationToken)
        {
            var result = await _unitOfWork
                .ExecuteStoredProcedureAsync<JudgmentReportsOverviewKpisDto>("dbo.sp_JudgmentReports_OverviewKpis");

            var kpis = result.FirstOrDefault();

            var response = new GetJudgmentReportsOverviewKpisResponse
            {
                CurrentBlogsCount = kpis?.CurrentBlogsCount ?? 0,
                AvgJudgmentCompletionDays = kpis?.AvgJudgmentCompletionDays,
                CompletionRatePercent = kpis?.CompletionRatePercent ?? 0,
                TotalJudgmentsCount = kpis?.TotalJudgmentsCount ?? 0,
                ArchivedBlogsCount = kpis?.ArchivedBlogsCount ?? 0,
                PublishedJudgmentsCount = kpis?.PublishedJudgmentsCount ?? 0,
                SelectedJudgmentsCount = kpis?.SelectedJudgmentsCount ?? 0,
                ExcludedJudgmentsCount = kpis?.ExcludedJudgmentsCount ?? 0,
            };

            return Result<GetJudgmentReportsOverviewKpisResponse>.Success(response);
        }
    }
}
