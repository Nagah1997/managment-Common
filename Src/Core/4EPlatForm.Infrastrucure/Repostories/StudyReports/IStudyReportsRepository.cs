using _4EPlatform.Infrastrucure.StoredTables;

namespace _4EPlatForm.Infrastrucure.Repostories.StudyReports
{
    public interface IStudyReportsRepository
    {
        Task<(List<StudyReportsCurrentStudyDto> Studies, int TotalCount)> GetCurrentStudiesAsync(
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
            CancellationToken cancellationToken);
    }
}
