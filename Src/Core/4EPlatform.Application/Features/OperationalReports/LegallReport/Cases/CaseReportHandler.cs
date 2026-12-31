using _4EPlatForm.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Cases
{
    public class CaseReportHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _stringLocalizer
    ) : IRequestHandler<CaseReportQuery, Result<CaseReportResponse>>
    {
        /// <summary>
        /// Processes a case report query and returns case data with pagination and statistics.
        /// </summary>
        /// <param name="request">The query parameters for retrieving case reports.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the case report response.</returns>

        public async Task<Result<CaseReportResponse>> Handle(
            CaseReportQuery request,
            CancellationToken cancellationToken)
        {


            var (Cases, TotalCount) = await GetCasesAsync(request);

            var caseStatistics = await GetCaseStatisticsAsync();
            return Result<CaseReportResponse>.Success(
                new CaseReportResponse
                {
                    Cases = Cases,
                    TotalItems = TotalCount,
                    TotalPages = (int)Math.Ceiling((double)TotalCount / request.PageSize),
                    PageIndex = request.PageNumber,
                    PageSize = request.PageSize,
                    CaseStatistics = caseStatistics
                },
                _stringLocalizer["RetrievedSuccessfully"]);
        }

        public async Task<(List<CaseReportReportDto> Cases, int TotalCount)> GetCasesAsync(CasesRequest request)
        {
            SqlParameter[] inputParameters = GetinputParameters(request);

            // 3️⃣ Output Parameter
            var outputParameter = new SqlParameter("@TotalCount", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            // 4️⃣ تنفيذ الـ Stored Procedure
            var sqlResults = await _unitOfWork.ExecuteStoredProcedureWithOutputAsync<GetAllCasesSqlDto>(
                "sp_GetCasesS",
                inputParameters,
                outputParameter
            );

            var totalCount = sqlResults.TotalCount;

            // 5️⃣ تحويل البيانات
            var cases = sqlResults.Results.Select(sql => new CaseReportReportDto
            {
                Id = ConvertToGuid(sql.Id) ?? Guid.Empty,
                Code = sql.Code,
                CaseName = sql.CaseName,
                IsClaimed = sql.IsClaimed ?? false,
                PleadingStatus = (PleadingStatus?)sql.PleadingStatus,
                ExecutionStatus = (ExecutionStatus?)sql.ExecutionStatus,
                CaseStatus = (CaseStatus)sql.CaseStatus,
                LitigationDays = sql.LitigationDays ?? 0,
                //CurrentCaseStatusId = ConvertToGuid(sql.CurrentCaseStatusId),
                //CurrentCaseStatusEn = sql.CurrentCaseStatusEn,
                //CurrentCaseStatusAr = sql.CurrentCaseStatusAr,
                //CurrentPleadingStageId = ConvertToGuid(sql.CurrentPleadingStageId),
                //CurrentPleadingStageEn = sql.CurrentPleadingStageEn,
                //CurrentPleadingStageAr = sql.CurrentPleadingStageAr,
                //LawsuitTypeId = ConvertToGuid(sql.LawsuitTypeId),
                //LawsuitTypeEn = sql.LawsuitTypeEn,
                //LawsuitTypeAr = sql.LawsuitTypeAr,
                CaseResult = sql.CaseResult != null
                    ? (CaseResult)(sql.CaseResult)
                    : null,
                //RegulatoryDurationNameAr = sql.RegulatoryDurationNameAr,
                //RegulatoryDurationNameEn = sql.RegulatoryDurationNameEn,
                //RegulatoryDurationNumberOfDays = ConvertToInt(sql.RegulatoryDurationNumberOfDays),
                CasePleadingStageDto = !string.IsNullOrEmpty(sql.CurrentPleadingStageData)
                    ? JsonSerializer.Deserialize<CasePleadingStageDto>(sql.CurrentPleadingStageData)
                    : null,
                CaselkCaseStatus = !string.IsNullOrEmpty(sql.CurrentCaseStatusData)
                    ? JsonSerializer.Deserialize<CaselkCaseStatus>(sql.CurrentCaseStatusData)
                    : null,
                LawsuitCaseTypeDto = !string.IsNullOrEmpty(sql.LawsuitTypeData)
                    ? JsonSerializer.Deserialize<LawsuitCaseTypeDto>(sql.LawsuitTypeData)
                    : null,

                caseRegulatoryDurationDto = !string.IsNullOrEmpty(sql.RegulatoryDurationData)
                    ? JsonSerializer.Deserialize<CaseRegulatoryDurationDto>(sql.RegulatoryDurationData)
                    : null,

                CasePersons = !string.IsNullOrEmpty(sql.CasePersons) ? JsonSerializer.Deserialize<List<AllCasePersonDto>>(sql.CasePersons)?.ToList() : new List<AllCasePersonDto>(),
                TeamMembers = !string.IsNullOrEmpty(sql.TeamMembers) ?
                JsonSerializer.Deserialize<List<CaseTeamMemberDto>>(sql.TeamMembers)?.ToList()
                : new List<CaseTeamMemberDto>(),
                CurrentOwners = !string.IsNullOrEmpty(sql.CurrentOwners) ? JsonSerializer.Deserialize<List<CurrentOwners>>(sql.CurrentOwners)?.ToList() : new List<CurrentOwners>(),

                LawsuitDate = sql.LawsuitDate,

                Defendant = !string.IsNullOrEmpty(sql.Defendant) ? JsonSerializer.Deserialize<AllCasePersonDto>(sql.Defendant) : null,

                HighData = !string.IsNullOrEmpty(sql.HighData) ? JsonSerializer.Deserialize<HighDataDto>(sql.HighData) : null,
                ArchiveData = sql.ArchiveData,
                nextSessionDate=sql.nextSessionDate,
                FromRegulatoryDuration = sql.FromRegulatoryDuration,
                ToRegulatoryDuration = sql.ToRegulatoryDuration,
                SummaryOfTheLawsuit=sql.SummaryOfTheLawsuit,
                AppelData = !string.IsNullOrEmpty(sql.AppelData) ? JsonSerializer.Deserialize<AppelData>(sql.AppelData) : null,
                JudgmentComment = sql.JudgmentComment,
                CaseCategories = !string.IsNullOrEmpty(sql.CaseCategories) ? JsonSerializer.Deserialize<List<AllCaseCategoryDto>>(sql.CaseCategories)?.ToList()
                : new List<AllCaseCategoryDto>(),
                courtTypeDto = !string.IsNullOrEmpty(sql.CourtTypeData) ? JsonSerializer.Deserialize<CourtTypeDto>(sql.CourtTypeData) : null,
                caseDirectionDto = !string.IsNullOrEmpty(sql.CaseDirectionData) ? JsonSerializer.Deserialize<CaseDirectionDto>(sql.CaseDirectionData) : null,
                Judgment =sql.Judgment,
                JudgmentDate= sql.JudgmentDate,


            }).ToList();

            return (cases, totalCount);
        }


        public async Task<CaseStatisticsDto> GetCaseStatisticsAsync()
        {
            var result = await _unitOfWork.ExecuteStoredProcedureAsync<CaseStatisticsDto>(
                "sp_GetCaseStatistics"
            );

            var stats = result.FirstOrDefault();

            if (stats != null)
            {
                stats.TotalCases =stats.TotalCases; // ضمان عدم وجود قيم سالبة
                stats.CompletionRate = Math.Round(stats.CompletionRate ?? 0, 2);
                stats.CompletionRateChangePercent = Math.Round(stats.CompletionRateChangePercent ?? 0, 2);
                stats.AvgLitigationDays = Math.Round(stats.AvgLitigationDays ?? 0, 2);
                stats.AvgLitigationDaysChangePercent = Math.Round(stats.AvgLitigationDaysChangePercent ?? 0, 2);
                stats.NewCasesChangePercent = Math.Round(stats.NewCasesChangePercent ?? 0, 2);
            }

            return stats ?? new CaseStatisticsDto();
        }
        private static SqlParameter[] GetinputParameters(CasesRequest request)
        {
            // 1️⃣ إعداد المعاملات
            var userIds = request.UserIds != null && request.UserIds.Any()
                ? string.Join(",", request.UserIds)
                : null;

            var caseStatusIds = request.CaseStatusIds != null && request.CaseStatusIds.Any()
                ? string.Join(",", request.CaseStatusIds)
                : null;

            var lkPleadingStageIds = request.LKPleadingStageIds != null && request.LKPleadingStageIds.Any()
                ? string.Join(",", request.LKPleadingStageIds)
                : null;

            var caseResults = request.caseResults != null && request.caseResults.Any()
                ? string.Join(",", request.caseResults.Select(r => (int)r))
                : null;

            var caseStatus = request.CaseStatus != null && request.CaseStatus.Any()
                ? string.Join(",", request.CaseStatus.Select(s => (int)s))
                : null;

            var litigantIds = request.LitigantIdId != null && request.LitigantIdId.Any()
                ? string.Join(",", request.LitigantIdId)
                : null;

            var lkLawsuitTypeIds = request.LKLawsuitTypeId != null && request.LKLawsuitTypeId.Any()
                ? string.Join(",", request.LKLawsuitTypeId)
                : null;

            var typeCases = request.TypeCases != null && request.TypeCases.Any()
                ? string.Join(",", request.TypeCases.Select(s=>(int)s))
                : null;

            var pleadingStatus = request.PleadingStatus != null && request.PleadingStatus.Any()
                ? string.Join(",", request.PleadingStatus.Select(s => (int)s))    : null;

            var executionStatus = request.ExecutionStatus != null && request.ExecutionStatus.Any()
              ? string.Join(",", request.ExecutionStatus.Select(s => (int)s))  : null;

            // 2️⃣ إنشاء المعاملات
            var inputParameters = new SqlParameter[]
            {

                new SqlParameter("@PageNumber", request.PageNumber),

                new SqlParameter("@PageSize", request.PageSize),

                new SqlParameter("@Search", (object?)request.Search ?? DBNull.Value),

                new SqlParameter("@IsClaimed", (object?)request.IsClaimeds ?? DBNull.Value),

                new SqlParameter("@CaseStatusIds", (object?)caseStatusIds ?? DBNull.Value),

                new SqlParameter("@LKPleadingStageIds", (object?)lkPleadingStageIds ?? DBNull.Value),

                new SqlParameter("@CaseResults", (object?)caseResults ?? DBNull.Value),

                new SqlParameter("@CaseStatus", (object?)caseStatus ?? DBNull.Value),

                new SqlParameter("@UserIds", (object?)userIds ?? DBNull.Value),

                new SqlParameter("@LitigantIds", (object?)litigantIds ?? DBNull.Value),

                new SqlParameter("@LKLawsuitTypeIds", (object?)lkLawsuitTypeIds ?? DBNull.Value),

                new SqlParameter("@TypeCases", (object?)typeCases ?? DBNull.Value),

                new SqlParameter("@PleadingStatus", (object?)pleadingStatus ?? DBNull.Value),
                new SqlParameter("@ExecutionStatus", (object?)executionStatus ?? DBNull.Value),
                new SqlParameter("@CreationDateFrom", (object?)request.CreationDateFrom ?? DBNull.Value),
                new SqlParameter("@CreationDateTo", (object?)request.CreationDateTo ?? DBNull.Value),


            };
            return inputParameters;
        }

        private Guid? ConvertToGuid(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return null;

            if (Guid.TryParse(value, out Guid result))
                return result;

            return null;
        }

    }


}
