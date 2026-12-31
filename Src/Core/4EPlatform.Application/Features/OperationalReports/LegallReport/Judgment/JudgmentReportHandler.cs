using _4EPlatForm.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Judgment
{
    public class JudgmentReportHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _stringLocalizer
) : IRequestHandler<JudgmentReportQuery, Result<JudgmentReortResponse>>
    {

        /// <summary>
        /// Retrieves a paginated list of judgment reports and associated statistics based on the specified query
        /// parameters.
        /// </summary>
        /// <param name="request">The query parameters for retrieving judgment reports.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the judgment report retrieval.</returns>

        public async Task<Result<JudgmentReortResponse>> Handle(
            JudgmentReportQuery request,
            CancellationToken cancellationToken)
        {


            var (judgmentsList, TotalCount) = await GetJudgmentsListAsync(request);

            var judgmentStatisticsDto = await GetJudgmentStatisticsAsync();

            return Result<JudgmentReortResponse>.Success(
                new JudgmentReortResponse
                {
                    judgmentLists = judgmentsList,
                    TotalItems = TotalCount,
                    TotalPages = (int)Math.Ceiling((double)TotalCount / request.PageSize),
                    PageIndex = request.PageNumber,
                    PageSize = request.PageSize,
                    judgmentStatistics = judgmentStatisticsDto
                },
                _stringLocalizer["RetrievedSuccessfully"]);
        }

        public async Task<(List<JudgmentListDto> Judgments, int TotalCount)> GetJudgmentsListAsync(JudgmentFilterDto filter)
        {
            // ... (إعداد parameters)...
            // تحويل القوائم إلى strings
            var pleadingStageIds = filter.PleadingStageIds != null && filter.PleadingStageIds.Any()
                ? string.Join(",", filter.PleadingStageIds)
                : null;

            var caseResults = filter.CaseResults != null && filter.CaseResults.Any()
                ? string.Join(",", filter.CaseResults.Select(x => (int)x))
                : null;

            var litigantIds = filter.LitigantIds != null && filter.LitigantIds.Any()
                ? string.Join(",", filter.LitigantIds)
                : null;

            var userIds = filter.UserIds != null && filter.UserIds.Any()
                ? string.Join(",", filter.UserIds)
                : null;

            var lKLawsuitTypeIds = filter.LKLawsuitTypeId != null && filter.LKLawsuitTypeId.Any()
               ? string.Join(",", filter.LKLawsuitTypeId)
               : null;
            var rgulatoryDurationIds = filter.RegulatoryDurationIds != null && filter.RegulatoryDurationIds.Any()
              ? string.Join(",", filter.RegulatoryDurationIds)
              : null;

            var parameters = new[]
            {
        new SqlParameter("@PageNumber", filter.PageNumber),
        new SqlParameter("@PageSize", filter.PageSize),
        new SqlParameter("@Search", (object?)filter.Search ?? DBNull.Value),
        new SqlParameter("@JudgmentNumber", (object?)filter.JudgmentNumber ?? DBNull.Value),
        new SqlParameter("@PleadingStageIds", (object?)pleadingStageIds ?? DBNull.Value),
        new SqlParameter("@IsClaimed", (object?)filter.IsClaimed ?? DBNull.Value),
        new SqlParameter("@CaseResults", (object?)caseResults ?? DBNull.Value),
        new SqlParameter("@RegulatoryDurationId", (object?)rgulatoryDurationIds ?? DBNull.Value),
        new SqlParameter("@ReceivedFromDate", (object?)filter.ReceivedFromDate ?? DBNull.Value),
        new SqlParameter("@ReceivedToDate", (object?)filter.ReceivedToDate ?? DBNull.Value),
        new SqlParameter("@LitigantIds", (object?)litigantIds ?? DBNull.Value),
        new SqlParameter("@UserIds", (object?)userIds ?? DBNull.Value),
        new SqlParameter("@LKLawsuitTypeIds", (object?)lKLawsuitTypeIds ?? DBNull.Value),

        new SqlParameter("@TotalCount", SqlDbType.Int) { Direction = ParameterDirection.Output }
    };
            var result = await _unitOfWork.ExecuteStoredProcedureWithOutputAsync<JudgmentListSqlDto>(
                "sp_GetJudgmentsList",
                parameters.Take(parameters.Length - 1).ToArray(),
                parameters.Last()
            );

            var totalCount = result.TotalCount;

            // ============================================================
            // ✅ تحويل البيانات (Deserialize JSON Strings إلى Objects)
            // ============================================================
            var judgments = result.Results.Select(sql => new JudgmentListDto
            {
                // ========================================
                // معلومات القضية
                // ========================================
                CaseId = sql.CaseId ?? Guid.Empty,
                CaseCode = sql.CaseCode,
                CaseName = sql.CaseName,
                CaseStatus = sql.CaseStatus,
                IsClaimed = sql.IsClaimed,
                CaseResult = sql.CaseResult,
                LitigationDays = Math.Round(sql.LitigationDays ?? 0, 2) ,

                // ✅ LawsuitType - Deserialize JSON string to Object
                LawsuitType = !string.IsNullOrEmpty(sql.LawsuitTypeData)
                    ? JsonSerializer.Deserialize<LawsuitJudgmentTypeDto>(sql.LawsuitTypeData)
                    : null,

                // ========================================
                // معلومات الحكم
                // ========================================
                JudgmentNumber = sql.JudgmentNumber,
                JudgmentDate = sql.JudgmentDate,
                //ReceivedDate = sql.ReceivedDate,
                JudgmentComment = sql.JudgmentComment,
                CaseCreatedOn=sql.CaseCreatedOn,

                // ✅ PleadingStage - Deserialize JSON string to Object
                PleadingStage = !string.IsNullOrEmpty(sql.PleadingStageData)
                    ? JsonSerializer.Deserialize<JudgmentPleadingStageDto>(sql.PleadingStageData)
                    : null,

                // ✅ RegulatoryDuration - Deserialize JSON string to Object
                RegulatoryDuration = !string.IsNullOrEmpty(sql.RegulatoryDurationData)
                    ? JsonSerializer.Deserialize<JudgmentRegulatoryDurationDto>(sql.RegulatoryDurationData)
                    : null,

                // ✅ Representatives - Deserialize JSON string to List
                MmberDtos = !string.IsNullOrEmpty(sql.Representatives)
                    ? JsonSerializer.Deserialize<List<JudgmentTeamMmberDto>>(sql.Representatives)
                    : new List<JudgmentTeamMmberDto>(),

                // ✅ Litigants - Deserialize JSON string to List
                Litigants = !string.IsNullOrEmpty(sql.Litigants)
                    ? JsonSerializer.Deserialize<List<JudgmentLitigantJudgmentDto>>(sql.Litigants)
                    : new List<JudgmentLitigantJudgmentDto>(),

                // ✅ JudgmentFile - Deserialize JSON string to Object
                JudgmentFile = !string.IsNullOrEmpty(sql.JudgmentFile)
                    ? JsonSerializer.Deserialize<JudgmentFileDto>(sql.JudgmentFile)
                    : null,

                // ✅ CurrentOwner - Deserialize JSON string to Object
                CurrentOwner = !string.IsNullOrEmpty(sql.CurrentOwner)
                    ? JsonSerializer.Deserialize<JudgmentCurrentOwnerDto>(sql.CurrentOwner)
                    : null
            }).ToList();

            return (judgments, totalCount);
        }

        public async Task<JudgmentStatisticsDto> GetJudgmentStatisticsAsync()
        {
            var result = await _unitOfWork.ExecuteStoredProcedureAsync<JudgmentStatisticsDto>(
                "sp_GetJudgmentStatistics"
            );

            var stats = result.FirstOrDefault();

            if (stats != null)
            {
                stats.TotalJudgments = stats.TotalJudgments > 0 ? stats.TotalJudgments : 0;
                stats.TotalJudgmentsChangePercent = Math.Round(stats.TotalJudgmentsChangePercent, 2);
                stats.ForBOGRate = Math.Round(stats.ForBOGRate, 2);
                stats.ForBOGRateChangePercent = Math.Round(stats.ForBOGRateChangePercent, 2);
                stats.AgainstBOGRate = Math.Round(stats.AgainstBOGRate, 2);
                stats.AgainstBOGRateChangePercent = Math.Round(stats.AgainstBOGRateChangePercent, 2);
                stats.AvgLitigationDays = Math.Round(stats.AvgLitigationDays ?? 0, 2);
                stats.AvgLitigationDaysChangePercent = Math.Round(stats.AvgLitigationDaysChangePercent ?? 0, 2);
            }

            return stats ?? new JudgmentStatisticsDto();
        }
    }

}
