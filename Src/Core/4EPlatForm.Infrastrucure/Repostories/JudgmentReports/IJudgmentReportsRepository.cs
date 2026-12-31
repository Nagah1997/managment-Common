using _4EPlatForm.Infrastrucure.StoredTables;

namespace _4EPlatForm.Infrastrucure.Repostories.JudgmentReports
{
    public interface IJudgmentReportsRepository
    {
        Task<(List<JudgmentReportsBlogArchiveDto> Blogs, int TotalCount)> GetBlogsArchiveListAsync(
            string? search,
            int? blogType,
            int? stageType,
            Guid? teamMemberId,
            string? blogIds,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);

        Task<(List<JudgmentReportsReturnedJudgmentDto> Judgments, int TotalCount)> GetReturnedJudgmentsListAsync(
            string? search,
            int? blogType,
            int? currentStageType,
            int? returnedToStageType,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);
    }
}
