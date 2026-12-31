using _4EPlatform.Application.Features.OperationalReports;

namespace _4EPlatform.Application.Features.OperationalReports.StudyParticipationsReport
{
    public class StudyParticipationsFilterOptionsResponse
    {
        public SharesKpiDto? KPIs { get; set; }
        public List<StudyReferenceIdOption> ReferenceIds { get; set; } = new();
        public List<OrgOption> Organizations { get; set; } = new();
        public List<UserOption> PossibleCreators { get; set; } = new();
    }
}
