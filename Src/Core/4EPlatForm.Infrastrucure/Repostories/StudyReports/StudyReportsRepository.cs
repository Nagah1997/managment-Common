using _4EPlatform.Infrastrucure.StoredTables;
using Infrastrucure.Context;

namespace _4EPlatForm.Infrastrucure.Repostories.StudyReports
{
    public class StudyReportsRepository(AppDBContext _context) : IStudyReportsRepository
    {
        public async Task<(List<StudyReportsCurrentStudyDto> Studies, int TotalCount)> GetCurrentStudiesAsync(
            Guid currentUserId,
            int? studyType,
            int? studyStatus,
            Guid? transactionTypeId,
            int? studyWeight,
            DateTime? finalDateTo,
            Guid? studyDirectionId,
            Guid? transactionLevelId,
            Guid? secretLevelId,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var studies = await _context.Set<StudyReportsCurrentStudyDto>()
                .FromSqlInterpolated($@"EXEC dbo.sp_StudyReports_CurrentStudiesList
                    @CurrentUserId = {currentUserId},
                    @StudyType = {studyType},
                    @StudyStatus = {studyStatus},
                    @TransactionTypeId = {transactionTypeId},
                    @StudyWeight = {studyWeight},
                    @FinalDateTo = {finalDateTo},
                    @StudyDirectionId = {studyDirectionId},
                    @TransactionLevelId = {transactionLevelId},
                    @SecretLevelId = {secretLevelId},
                    @Search = {search},
                    @PageNumber = {pageNumber},
                    @PageSize = {pageSize}")
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var totalCount = studies.FirstOrDefault()?.TotalCount ?? 0;

            return (studies, totalCount);
        }
    }
}
