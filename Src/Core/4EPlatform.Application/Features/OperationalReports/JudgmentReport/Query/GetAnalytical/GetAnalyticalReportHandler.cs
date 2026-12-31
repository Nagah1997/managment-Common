using _4EPlatForm.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;

namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetAnalytical
{
    public class GetAnalyticalReportHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAnalyticalReportQuery, Result<GetAnalyticalReportResponse>>
    {

        /// <summary>
        /// Processes an analytical report query and returns the analytical report result.
        /// </summary>
        /// <param name="request">The query containing parameters for generating the analytical report.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the analytical report result.</returns>

        public async Task<Result<GetAnalyticalReportResponse>> Handle(GetAnalyticalReportQuery request, CancellationToken cancellationToken)
        {
            var req = request.Request;

            var blogIds = req.BlogIds != null && req.BlogIds.Any()
                ? string.Join(",", req.BlogIds)
                : null;

            await using var reader = await _unitOfWork.ExecuteStoredProcedureMultiResultAsync(
                "dbo.sp_JudgmentReports_Analytical",
                new SqlParameter("@BlogType", (object?)(int?)req.BlogType ?? DBNull.Value),
                new SqlParameter("@BlogIds", (object?)blogIds ?? DBNull.Value));

            var kpisList = await reader.ReadNextAsync<JudgmentReportsAnalyticalKpisDto>();
            var humanRows = await reader.ReadNextAsync<JudgmentReportsPerformanceOutcomeDto>();
            var aiRows = await reader.ReadNextAsync<JudgmentReportsPerformanceOutcomeDto>();
            var stageDurations = await reader.ReadNextAsync<JudgmentReportsStageDurationDto>();
            var exclusionCriteria = await reader.ReadNextAsync<JudgmentReportsExclusionCriterionDto>();

            var kpis = kpisList.FirstOrDefault();

            var response = new GetAnalyticalReportResponse
            {
                ReworkRatePercent = kpis?.ReworkRatePercent ?? 0,
                ClassificationAccuracyPercent = kpis?.ClassificationAccuracyPercent ?? 0,
                AvgSelectionDurationDays = kpis?.AvgSelectionDurationDays,

                HumanPerformance = ToBreakdown(humanRows),
                AiPerformance = ToBreakdown(aiRows),

                StageDurations = stageDurations.Select(x => new StageDurationItemDto
                {
                    StageType = (JudgmentStageType)x.StageType,
                    AvgDurationDays = x.AvgDurationDays
                }).ToList(),

                ExclusionCriteria = exclusionCriteria.Select(x => new ExclusionCriterionItemDto
                {
                    StandardId = x.StandardId,
                    Description = x.Description,
                    CaseCount = x.CaseCount,
                    Percentage = x.Percentage
                }).ToList()
            };

            return Result<GetAnalyticalReportResponse>.Success(response);
        }

        private static PerformanceBreakdownDto ToBreakdown(List<JudgmentReportsPerformanceOutcomeDto> rows)
        {
            return new PerformanceBreakdownDto
            {
                Approved = rows.FirstOrDefault(r => r.Outcome == "Approved")?.Cnt ?? 0,
                Modified = rows.FirstOrDefault(r => r.Outcome == "Modified")?.Cnt ?? 0,
                Rejected = rows.FirstOrDefault(r => r.Outcome == "Rejected")?.Cnt ?? 0,
            };
        }
    }
}
