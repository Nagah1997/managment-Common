using _4EPlatform.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetAnalytical
{
    public class GetAnalyticalReportHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAnalyticalReportQuery, Result<GetAnalyticalReportResponse>>
    {

        /// <summary>
        /// Retrieves an analytical report based on the specified query parameters.
        /// </summary>
        /// <param name="request">The query containing parameters for generating the analytical report.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the analytical report result.</returns>

        public async Task<Result<GetAnalyticalReportResponse>> Handle(GetAnalyticalReportQuery request, CancellationToken cancellationToken)
        {
            var req = request.Request;
            int? periodType = req.PeriodType.HasValue ? (int)req.PeriodType.Value : null;

            await using var reader = await _unitOfWork.ExecuteStoredProcedureMultiResultAsync(
                "dbo.sp_StudyReports_Analytical",
                new SqlParameter("@PeriodType", (object?)periodType ?? DBNull.Value),
                new SqlParameter("@FromDate", (object?)req.FromDate ?? DBNull.Value),
                new SqlParameter("@ToDate", (object?)req.ToDate ?? DBNull.Value));

            var secretLevelDuration = await reader.ReadNextAsync<StudyReportsSecretLevelDurationDto>();
            var studyTypeDuration = await reader.ReadNextAsync<StudyReportsStudyTypeDurationDto>();
            var statusDistribution = await reader.ReadNextAsync<StudyReportsStatusDistributionDto>();
            var topCategoriesUsage = await reader.ReadNextAsync<StudyReportsTopCategoryUsageDto>();

            var response = new GetAnalyticalReportResponse
            {
                SecretLevelDuration = secretLevelDuration,
                StudyTypeDuration = studyTypeDuration,
                StatusDistribution = statusDistribution,
                TopCategoriesUsage = topCategoriesUsage
            };

            return Result<GetAnalyticalReportResponse>.Success(response);
        }
    }
}
