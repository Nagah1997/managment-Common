using _4EPlatform.Infrastrucure.StoredTables;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetCurrentStudies
{
    public class GetCurrentStudiesResponse : ResponsePagination
    {
        public List<StudyReportsCurrentStudyDto> Studies { get; set; } = new();
    }
}
