using _4EPlatForm.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.ExecutionCases
{
    public class ExecutionReportHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _stringLocalizer
) : IRequestHandler<ExecutionReportQuery, Result<ExecutionReportResponse>>
    {

        /// <summary>
        /// Handles an execution report query and returns a paginated execution report response with statistics.
        /// </summary>
        /// <param name="request">The query containing parameters for retrieving execution report data.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the execution report response.</returns>

        public async Task<Result<ExecutionReportResponse>> Handle(
            ExecutionReportQuery request,
            CancellationToken cancellationToken)
        {


            var (ExecutionCasesList, TotalCount) = await GetExecutionCasesListAsync(request);

            var statisticsDto = await GetExecutionStatisticsAsync();
            //var sessionStatisticsDto = await GetSessionStatisticsAsync();
            return Result<ExecutionReportResponse>.Success(
                new ExecutionReportResponse
                {
                    executionListDtos = ExecutionCasesList,
                    TotalItems = TotalCount,
                    TotalPages = (int)Math.Ceiling((double)TotalCount / request.PageSize),
                    PageIndex = request.PageNumber,
                    PageSize = request.PageSize,
                    statisticsDto = statisticsDto
                },
                _stringLocalizer["RetrievedSuccessfully"]);
        }

        public async Task<(List<ExecutionListDto> Cases, int TotalCount)> GetExecutionCasesListAsync(ExecutionFilterDto filter)
        {
            // 1️⃣ تحويل القوائم إلى Strings مفصولة بفواصل
            var caseResults = filter.CaseResults != null && filter.CaseResults.Any()
                ? string.Join(",", filter.CaseResults.Select(x => (int)x))
                : null;

            var lawsuitTypeIds = filter.LawsuitTypeIds != null && filter.LawsuitTypeIds.Any()
                ? string.Join(",", filter.LawsuitTypeIds)
                : null;

            var caseStatuses = filter.CaseStatuses != null && filter.CaseStatuses.Any()
                ? string.Join(",", filter.CaseStatuses.Select(x => (int)x))
                : null;

            var litigantIds = filter.LitigantIds != null && filter.LitigantIds.Any()
                ? string.Join(",", filter.LitigantIds)
                : null;

            var userIds = filter.UserIds != null && filter.UserIds.Any()
                ? string.Join(",", filter.UserIds)
                : null;

            var executionStatuses = filter.ExecutionStatuses != null && filter.ExecutionStatuses.Any()
                ? string.Join(",", filter.ExecutionStatuses.Select(x => (int)x))
                : null;

            var lkCaseStatusIds = filter.LkCaseStatusIds != null && filter.LkCaseStatusIds.Any()
                ? string.Join(",", filter.LkCaseStatusIds)
                : null;

            // 2️⃣ إنشاء المعاملات
            var parameters = new[]
            {
    // Pagination
    new SqlParameter("@PageNumber", filter.PageNumber),
    new SqlParameter("@PageSize", filter.PageSize),
    
    // 1️⃣ بحث
    new SqlParameter("@Search", (object?)filter.Search ?? DBNull.Value),
    
    // 2️⃣ نوع القضية
    new SqlParameter("@ExecutionType", (object?)filter.ExecutionType ?? DBNull.Value),
    
    // 3️⃣ حالة الديوان
    new SqlParameter("@IsClaimed", (object?)filter.IsClaimed ?? DBNull.Value),
    
    // 4️⃣ نتيجة القضية
    new SqlParameter("@CaseResults", (object?)caseResults ?? DBNull.Value),
    
    // 5️⃣ نوع الدعوى
    new SqlParameter("@LawsuitTypeIds", (object?)lawsuitTypeIds ?? DBNull.Value),
    
    // 6️⃣ الحالة النسبية
    new SqlParameter("@CaseStatuses", (object?)caseStatuses ?? DBNull.Value),
    
    // 7️⃣ تاريخ الجلسة القادمة (من)
    new SqlParameter("@SessionFromDate", (object?)filter.SessionFromDate ?? DBNull.Value),
    
    // 7️⃣ تاريخ الجلسة القادمة (إلى)
    new SqlParameter("@SessionToDate", (object?)filter.SessionToDate ?? DBNull.Value),
    
    // 8️⃣ الخصوم
    new SqlParameter("@LitigantIds", (object?)litigantIds ?? DBNull.Value),
    
    // 9️⃣ المستخدمين
    new SqlParameter("@UserIds", (object?)userIds ?? DBNull.Value),
    
    // 🔟 حالة التنفيذ
    new SqlParameter("@ExecutionStatuses", (object?)executionStatuses ?? DBNull.Value),
    
    // 1️⃣1️⃣ حالة القضية (LkCaseStatus)
    new SqlParameter("@LkCaseStatusIds", (object?)lkCaseStatusIds ?? DBNull.Value),
};
            // Output
            var OutsqlParameter = new SqlParameter("@TotalCount", SqlDbType.Int) { Direction = ParameterDirection.Output };

            var result = await _unitOfWork.ExecuteStoredProcedureWithOutputAsync<ExecutionListSqlDto>(
                "[4EPlatform.Common].[dbo].[sp_GetExecutionCasesList]",
                parameters.ToArray(),
                OutsqlParameter
            );

            var totalCount = result.TotalCount;

            // ============================================================
            // ✅ تحويل البيانات (Deserialize JSON Strings إلى Objects)
            // ============================================================
            var cases = result.Results.Select(sql => new ExecutionListDto
            {
                CaseId = sql.CaseId,
                Code = sql.Code,
                CaseName = sql.CaseName,
                IsClaimed = sql.IsClaimed,
                CaseStatus = sql.CaseStatus,
                ExecutionStatus = sql.ExecutionStatus,
                CreatedOn = sql.CreatedOn,
                UpdatedOn = sql.UpdatedOn,
                LKLawsuitTypeId = sql.LKLawsuitTypeId,
                RegulatoryDurationId = sql.RegulatoryDurationId,
                FromRegulatoryDuration = sql.FromRegulatoryDuration,
                ToRegulatoryDuration = sql.ToRegulatoryDuration,
                RegulatoryDurationName = sql.RegulatoryDurationName,
                RegulatoryDurationDays = sql.RegulatoryDurationDays,
                LitigationDays = sql.LitigationDays,
                NextSessionDate = sql.NextSessionDate,
                CaseResult = sql.CaseResult,

                CaseCode = sql.CaseCode,
                LKPleadingStageId = sql.LKPleadingStageId,
                LKPleadingStageAr = sql.LKPleadingStageAr,
                LKPleadingStageEn = sql.LKPleadingStageEn,
                LkCaseStatusId = sql.LkCaseStatusId,
                LkCaseStatusAr = sql.LkCaseStatusAr,
                LkCaseStatusEn = sql.LkCaseStatusEn,
                IsImplement = sql.IsImplement,

                // ✅ Deserialize JSON
                LawsuitType = !string.IsNullOrEmpty(sql.LawsuitTypeData)
                    ? JsonSerializer.Deserialize<LawsuitTypeDto>(sql.LawsuitTypeData)
                    : null,

                Litigants = !string.IsNullOrEmpty(sql.Litigants)
                    ? JsonSerializer.Deserialize<List<LitigantDto>>(sql.Litigants)
                    : new List<LitigantDto>(),

                TeamMembers = !string.IsNullOrEmpty(sql.TeamMembers)
                    ? JsonSerializer.Deserialize<List<TeamMemberDto>>(sql.TeamMembers)
                    : new List<TeamMemberDto>()
            }).ToList();

            return (cases, totalCount);
        }

        public async Task<ExecutionStatisticsDto> GetExecutionStatisticsAsync()
        {
            var result = await _unitOfWork.ExecuteStoredProcedureAsync<ExecutionStatisticsDto>(
                "sp_GetExecutionStatistics"
            );

            var stats = result.FirstOrDefault();

            if (stats != null)
            {
                stats.FinishedExecutions = Math.Round(stats.FinishedExecutions, 0);
                stats.FinishedExecutionsChangePercent = Math.Round(stats.FinishedExecutionsChangePercent, 2);
                stats.OngoingExecutions = Math.Round(stats.OngoingExecutions, 0);
                stats.OngoingExecutionsChangePercent = Math.Round(stats.OngoingExecutionsChangePercent, 2);
                stats.DisputeExecutions = Math.Round(stats.DisputeExecutions, 0);
                stats.DisputeExecutionsChangePercent = Math.Round(stats.DisputeExecutionsChangePercent, 2);
                stats.TotalExecutions = Math.Round(stats.TotalExecutions, 0);
                stats.TotalExecutionsChangePercent = Math.Round(stats.TotalExecutionsChangePercent, 2);
            }

            return stats ?? new ExecutionStatisticsDto();
        }
    }

}
