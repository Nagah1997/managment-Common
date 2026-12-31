using _4EPlatForm.Infrastrucure.StoredTables;
using Infrastrucure.Context;

namespace _4EPlatForm.Infrastrucure.Repostories.JudgmentReports
{
    public class JudgmentReportsRepository(AppDBContext _context) : IJudgmentReportsRepository
    {
        public async Task<(List<JudgmentReportsBlogArchiveDto> Blogs, int TotalCount)> GetBlogsArchiveListAsync(
            string? search,
            int? blogType,
            int? stageType,
            Guid? teamMemberId,
            string? blogIds,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var blogs = await _context.Set<JudgmentReportsBlogArchiveDto>()
                .FromSqlInterpolated($@"EXEC dbo.sp_JudgmentReports_BlogsArchiveList
                    @Search = {search},
                    @BlogType = {blogType},
                    @StageType = {stageType},
                    @TeamMemberId = {teamMemberId},
                    @BlogIds = {blogIds},
                    @PageNumber = {pageNumber},
                    @PageSize = {pageSize}")
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var totalCount = blogs.FirstOrDefault()?.TotalCount ?? 0;

            return (blogs, totalCount);
        }

        public async Task<(List<JudgmentReportsReturnedJudgmentDto> Judgments, int TotalCount)> GetReturnedJudgmentsListAsync(
            string? search,
            int? blogType,
            int? currentStageType,
            int? returnedToStageType,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var judgments = await _context.Set<JudgmentReportsReturnedJudgmentDto>()
                .FromSqlInterpolated($@"EXEC dbo.sp_JudgmentReports_ReturnedJudgmentsList
                    @Search = {search},
                    @BlogType = {blogType},
                    @CurrentStageType = {currentStageType},
                    @ReturnedToStageType = {returnedToStageType},
                    @PageNumber = {pageNumber},
                    @PageSize = {pageSize}")
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var totalCount = judgments.FirstOrDefault()?.TotalCount ?? 0;

            return (judgments, totalCount);
        }
    }
}
