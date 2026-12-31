using _4EPlatform.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetCumulative
{
    public class GetCumulativeReportHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _stringLocalizer)
        : IRequestHandler<GetCumulativeReportQuery, Result<GetCumulativeReportResponse>>
    {

        /// <summary>
        /// Processes a cumulative report query and returns the report data for the specified or default date ranges.
        /// </summary>
        /// <param name="request">The query containing the date ranges for the cumulative report.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the cumulative report response or an error if the date ranges are invalid.</returns>

        public async Task<Result<GetCumulativeReportResponse>> Handle(GetCumulativeReportQuery request, CancellationToken cancellationToken)
        {
            var req = request.Request;

            var allProvided = req.Period1Start.HasValue && req.Period1End.HasValue
                && req.Period2Start.HasValue && req.Period2End.HasValue;
            var noneProvided = !req.Period1Start.HasValue && !req.Period1End.HasValue
                && !req.Period2Start.HasValue && !req.Period2End.HasValue;

            if (!allProvided && !noneProvided)
                return Result<GetCumulativeReportResponse>.Error(_stringLocalizer["CumulativeDateRangeRequired"]);

            DateTime period1Start, period1End, period2Start, period2End;

            if (noneProvided)
            {
                var today = DateTime.Today;
                var startOfYear = new DateTime(today.Year, 1, 1);
                var startOfMonth = new DateTime(today.Year, today.Month, 1);

                period1Start = startOfYear;
                period1End = startOfMonth.AddDays(-1) < startOfYear ? startOfYear : startOfMonth.AddDays(-1);
                period2Start = startOfMonth;
                period2End = today;
            }
            else
            {
                period1Start = req.Period1Start!.Value;
                period1End = req.Period1End!.Value;
                period2Start = req.Period2Start!.Value;
                period2End = req.Period2End!.Value;
            }

            await using var reader = await _unitOfWork.ExecuteStoredProcedureMultiResultAsync(
                "dbo.sp_StudyReports_Cumulative",
                new SqlParameter("@Period1Start", period1Start),
                new SqlParameter("@Period1End", period1End),
                new SqlParameter("@Period2Start", period2Start),
                new SqlParameter("@Period2End", period2End));

            var metricsComparison = await reader.ReadNextAsync<StudyReportsMetricComparisonDto>();
            var studyTypeComparison = await reader.ReadNextAsync<StudyReportsStudyTypeComparisonDto>();

            var response = new GetCumulativeReportResponse
            {
                MetricsComparison = metricsComparison,
                StudyTypeComparison = studyTypeComparison
            };

            return Result<GetCumulativeReportResponse>.Success(response);
        }
    }
}
