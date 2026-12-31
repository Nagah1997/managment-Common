using _4EPlatForm.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;
using System.Data;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.CaseNewsPaper
{
    public class CaseNewsPapertHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _stringLocalizer
    ) : IRequestHandler<CaseNewsPaperQuery, Result<CaseNewsPaperResponse>>
    {

        /// <summary>
        /// Processes a CaseNewsPaperQuery to retrieve case newspaper data, including statistics and pagination details.
        /// </summary>
        /// <param name="request">The query containing parameters for retrieving case newspaper information.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result with case newspaper data and related
        /// statistics.</returns>

        public async Task<Result<CaseNewsPaperResponse>> Handle(
            CaseNewsPaperQuery request,
            CancellationToken cancellationToken)
        {


            var (GetCaseNewsPaper, TotalCount) = await GetCaseNewsPaperAsync(request);

            var Statistics = await GetCaseNewsPaperStatisticsAsync();
            return Result<CaseNewsPaperResponse>.Success(
                new CaseNewsPaperResponse
                {
                    CaseNewsPaper = GetCaseNewsPaper,
                    TotalItems = TotalCount,
                    TotalPages = (int)Math.Ceiling((double)TotalCount / request.PageSize),
                    PageIndex = request.PageNumber,
                    PageSize = request.PageSize,
                    CaseNewsPaperStatistics = Statistics
                },
                _stringLocalizer["RetrievedSuccessfully"]);
        }

        public async Task<(List<CaseNewsPaperDto> Cases, int TotalCount)> GetCaseNewsPaperAsync(CaseNewsPaperRequest request)
        {
            SqlParameter[] parameters = Inputparameters(request);

            var outputParameter = new SqlParameter("@TotalItems", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            // 3️⃣ Output Parameter


            // =============================================
            // 4️⃣ تنفيذ الـ Stored Procedure بنفس الطريقة تماماً
            // =============================================
            var sqlResults = await _unitOfWork.ExecuteStoredProcedureWithOutputAsync<CaseNewsPaperDto>(
                "GetFilteredCaseNewsPapers",
                parameters, // تمرير المصفوفة كاملة
                outputParameter // تمرير معامل الـ Output الموجود في نهاية المصفوفة
            );

            // جلب العدد الإجمالي
            var totalCount = sqlResults.TotalCount;

            return (sqlResults.Results.ToList(), totalCount);
        }

        private static SqlParameter[] Inputparameters(CaseNewsPaperRequest request)
        {
            // تحويل CaseStatus (قائمة أرقام)
            var caseStatus = request.CaseStatus != null && request.CaseStatus.Any()
                ? string.Join(",", request.CaseStatus.Select(s => (int)s))
                : null;

            // تحويل CaseId (قائمة GUIDs) - استخدام null بدلاً من string.Empty
            var caseIdList = request.CaseId != null && request.CaseId.Any()
                ? string.Join(",", request.CaseId)
                : null;

            // تحويل CreateBy (قائمة GUIDs) - استخدام null بدلاً من string.Empty
            var createByList = request.CreateBy != null && request.CreateBy.Any()
                ? string.Join(",", request.CreateBy)
                : null;


            // =============================================
            // 2️⃣ إنشاء المعاملات (مصفوفة واحدة كما في الكود الأول)
            // =============================================
            var parameters = new SqlParameter[]
            {

                new SqlParameter("@CaseStatusList", (object?)caseStatus ?? DBNull.Value),

                new SqlParameter("@CaseNewsPaperType", request.caseNewsPaperType ?? (object)DBNull.Value),
    new SqlParameter("@CaseIdList", (object?)caseIdList ?? DBNull.Value),
    new SqlParameter("@CreateByList", (object?)createByList ?? DBNull.Value),
    new SqlParameter("@FormDate", request.FormData ?? (object)DBNull.Value),
    new SqlParameter("@ToDate", request.ToDate ?? (object)DBNull.Value),
                        new SqlParameter("@Search", (object?)request.Search ?? DBNull.Value),

    new SqlParameter("@PageSize", request.PageSize),
    new SqlParameter("@PageNumber", request.PageNumber),

        };
            return parameters;
        }

      

        public async Task<CaseNewsPaperStatisticsDto> GetCaseNewsPaperStatisticsAsync()
        {
            var result = await _unitOfWork.ExecuteStoredProcedureAsync<CaseNewsPaperStatisticsDto>(
                "sp_GetCaseNewsPaperStatistics"
            );

            var stats = result.FirstOrDefault();

            if (stats != null)
            {
                stats.AvgCompletionDays = Math.Round(stats.AvgCompletionDays, 2);
                stats.AvgCompletionDaysChangePercent = Math.Round(stats.AvgCompletionDaysChangePercent, 2);
                stats.PendingMemorandums = stats.PendingMemorandums > 0 ? stats.PendingMemorandums : 0;
                stats.PendingMemorandumsChangePercent = Math.Round(stats.PendingMemorandumsChangePercent, 2);
                stats.ApprovedMemorandums = stats.ApprovedMemorandums > 0 ? stats.ApprovedMemorandums : 0;
                stats.ApprovedMemorandumsChangePercent = Math.Round(stats.ApprovedMemorandumsChangePercent, 2);
                stats.TotalMemorandums = stats.TotalMemorandums > 0 ? stats.TotalMemorandums : 0;
                stats.TotalMemorandumsChangePercent = Math.Round(stats.TotalMemorandumsChangePercent, 2);
            }

            return stats ?? new CaseNewsPaperStatisticsDto();
        }

    }


}
