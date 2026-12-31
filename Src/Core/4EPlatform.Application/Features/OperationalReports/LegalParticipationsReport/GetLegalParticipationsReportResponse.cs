using _4EPlatform.Domain.View;

namespace _4EPlatform.Application.Features.OperationalReports.LegalParticipationsReport
{
    public class GetLegalParticipationsReportResponse
    {
        public List<SharesKpiViewEntity> KPIs { get; set; } = new List<SharesKpiViewEntity>();
        public List<LegalParticipationsReportDto> Participations { get; set; } = new List<LegalParticipationsReportDto>();
        
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }
}
