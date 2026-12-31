using _4EPlatform.Application.Features.OperationalReports;

namespace _4EPlatform.Application.Features.OperationalReports.LegalParticipationsReport
{
    public class LegalParticipationsFilterOptionsResponse
    {
        public SharesKpiDto? KPIs { get; set; }
        public List<LegalReferenceIdOption> ReferenceIds { get; set; } = new();
        public List<OrgOption> Organizations { get; set; } = new();
        public List<UserOption> PossibleCreators { get; set; } = new();
    }
}
