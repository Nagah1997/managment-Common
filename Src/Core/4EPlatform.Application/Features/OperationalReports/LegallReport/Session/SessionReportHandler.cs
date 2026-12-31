using _4EPlatForm.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Session
{
    public class SessionReportHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _stringLocalizer
    ) : IRequestHandler<SessionReportQuery, Result<SessionReportResponse>>
    {

        /// <summary>
        /// Processes a session report query asynchronously and returns a result containing the session report response
        /// with session data, statistics, and pagination details.
        /// </summary>
        /// <param name="request">The session report query specifying filtering and pagination options.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing a result with the session report response.</returns>

        public async Task<Result<SessionReportResponse>> Handle(
            SessionReportQuery request,
            CancellationToken cancellationToken)
        {


            var (Sessions, TotalCount) = await GetSessionListAsync(request);

            var sessionStatisticsDto = await GetSessionStatisticsAsync();
            return Result<SessionReportResponse>.Success(
                new SessionReportResponse
                {
                    Sessions = Sessions,
                    TotalItems = TotalCount,
                    TotalPages = (int)Math.Ceiling((double)TotalCount / request.PageSize),
                    PageIndex = request.PageNumber,
                    PageSize = request.PageSize,
                    SessionStatistics = sessionStatisticsDto
                },
                _stringLocalizer["RetrievedSuccessfully"]);
        }

        public async Task<(List<SessionListDto> Sessions, int TotalCount)> GetSessionListAsync(SessionFilterDto filter)
        {
            // ============================================================
            // 1️⃣ تحويل القوائم إلى Strings مفصولة بفواصل
            // ============================================================
            SqlParameter[] parameters = InputParameters(filter);
            // 3️⃣ Output Parameter
            var outputParameter = new SqlParameter("@TotalCount", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            // ============================================================
            // 3️⃣ تنفيذ الـ Stored Procedure
            // ============================================================
            var sqlResults = await _unitOfWork.ExecuteStoredProcedureWithOutputAsync<SessionListSqlDto>(
                "sp_GetSessionList",
                parameters.ToArray(),
                outputParameter
            );

            var totalCount = sqlResults.TotalCount;

            // ============================================================
            // 4️⃣ تحويل النتائج
            // ============================================================
            var sessions = sqlResults.Results.Select(s => new SessionListDto
            {
                SessionId = s.SessionId ?? Guid.Empty,
                SessionNumber = s.SessionNumber,
                SessionDate = s.SessionDate,
                SessionTime = s.SessionTime,
                SessionResult = s.SessionResult,
                SessionStatus = s.SessionStatus,

                CaseCode = s.CaseCode,
                CaseName = s.CaseName,
                CaseStatus = s.CaseStatus,
                IsClaimed = s.IsClaimed,

                LawsuitTypeId = ConvertToGuid(s.LawsuitTypeId),
                LawsuitTypeEn = s.LawsuitTypeEn,
                LawsuitTypeAr = s.LawsuitTypeAr,

                PleadingStageName = s.PleadingStageName,
                PleadingStageType = ConvertToInt(s.PleadingStageType),

                FromRegulatoryDuration = s.FromRegulatoryDuration,
                ToRegulatoryDuration = s.ToRegulatoryDuration,
                RegulatoryDurationDays = s.RegulatoryDurationDays,
                RegulatoryDurationName = s.RegulatoryDurationName,

                IsAttended = s.IsAttended,
                AttendanceStatus = s.AttendanceStatus,

                JudgmentComment = s.JudgmentComment,
                JudgmentStatus = s.JudgmentStatus,
                Representativ = !string.IsNullOrEmpty(s.Representativ)
                ? JsonSerializer.Deserialize<List<SessionRepresentativeDto>>(s.Representativ)?.FirstOrDefault() : null,

                Researcher = !string.IsNullOrEmpty(s.Researcher) ? JsonSerializer.Deserialize<List<SessionRepresentativeDto>>(s.Researcher)?.FirstOrDefault() : null,
                Litigants = !string.IsNullOrEmpty(s.Litigants) ? JsonSerializer.Deserialize<List<SessionListDtoCasePersonDto>>(s.Litigants) : new List<SessionListDtoCasePersonDto>(),
                CaseStageAttachments = !string.IsNullOrEmpty(s.CaseStageAttachments)
                ? JsonSerializer.Deserialize<List<CaseStageAttachmentsDto>>(s.CaseStageAttachments) : new List<CaseStageAttachmentsDto>(),

                CaseResult = s.CaseResult,
            }).ToList();

            return (sessions, totalCount);
        }

        private static SqlParameter[] InputParameters(SessionFilterDto filter)
        {
            var pleadingStageIds = filter.PleadingStageIds != null && filter.PleadingStageIds.Any()
                ? string.Join(",", filter.PleadingStageIds)
                : null;

            var sessionResults = filter.SessionResults != null && filter.SessionResults.Any()
                ? string.Join(",", filter.SessionResults.Select(x => (int)x))
                : null;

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


            var caseIds = filter.CaseId != null && filter.CaseId.Any()
                ? string.Join(",", filter.CaseId)
                : null;

            var sessionStatus = filter.SessionStatus != null && filter.SessionStatus.Any()
                ? string.Join(",", filter.SessionStatus.Select(x => (int)x))
                : null;

            // ============================================================
            // 2️⃣ إعداد المعاملات
            // ============================================================
            var parameters = new[]
            {
        new SqlParameter("@PageNumber", filter.PageNumber),
        new SqlParameter("@PageSize", filter.PageSize),
        new SqlParameter("@Search", (object?)filter.Search ?? DBNull.Value),
        new SqlParameter("@PleadingStageIds", (object?)pleadingStageIds ?? DBNull.Value),
        new SqlParameter("@IsClaimed", (object?)filter.IsClaimed ?? DBNull.Value),
        new SqlParameter("@SessionResults", (object?)sessionResults ?? DBNull.Value),
        new SqlParameter("@IsAttended", (object?)filter.IsAttended ?? DBNull.Value),
        new SqlParameter("@CaseResults", (object?)caseResults ?? DBNull.Value),
        new SqlParameter("@LawsuitTypeIds", (object?)lawsuitTypeIds ?? DBNull.Value),
        new SqlParameter("@CaseStatuses", (object?)caseStatuses ?? DBNull.Value),
        new SqlParameter("@LitigantIds", (object?)litigantIds ?? DBNull.Value),
        new SqlParameter("@UserIds", (object?)userIds ?? DBNull.Value),
        new SqlParameter("@FromDate", (object?)filter.FromDate ?? DBNull.Value),
        new SqlParameter("@ToDate", (object?)filter.ToDate ?? DBNull.Value),
        new SqlParameter("@SessionStatus", (object?)sessionStatus ?? DBNull.Value),
        new SqlParameter("@IsUpcoming", (object?)filter.IsUpcoming ?? DBNull.Value),
        new SqlParameter("@CaseIds", (object?)caseIds ?? DBNull.Value)
    };
            return parameters;
        }

        public async Task<SessionStatisticsDto> GetSessionStatisticsAsync()
        {
            var result = await _unitOfWork.ExecuteStoredProcedureAsync<SessionStatisticsDto>(
                "[sp_GetSessionStatistics]"
            );
            var stats = result.FirstOrDefault();

            if (stats != null)
            {
                // ✅ التأكد من وجود قيم صحيحة (نفس نمط القضايا)
                stats.TotalSessions = stats.TotalSessions > 0 ? stats.TotalSessions : 0;
                stats.SessionsChangePercent = Math.Round(stats.SessionsChangePercent, 2);
                stats.AttendanceRate = stats.AttendanceRate > 0 ? Math.Round(stats.AttendanceRate, 2) : 0;
                stats.AttendanceRateChangePercent = Math.Round(stats.AttendanceRateChangePercent, 2);
                stats.AbsenceRate = stats.AbsenceRate > 0 ? Math.Round(stats.AbsenceRate, 2) : 0;
                stats.AbsenceRateChangePercent = Math.Round(stats.AbsenceRateChangePercent, 2);
                stats.DelayRate = stats.DelayRate > 0 ? Math.Round(stats.DelayRate, 2) : 0;
                stats.DelayRateChangePercent = Math.Round(stats.DelayRateChangePercent, 2);
            }

            return stats ?? new SessionStatisticsDto();
        }
        private Guid? ConvertToGuid(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return null;
            if (Guid.TryParse(value, out Guid result))
                return result;
            return null;
        }

        private int? ConvertToInt(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return null;
            if (int.TryParse(value, out int result))
                return result;
            return null;
        }
    }


}
