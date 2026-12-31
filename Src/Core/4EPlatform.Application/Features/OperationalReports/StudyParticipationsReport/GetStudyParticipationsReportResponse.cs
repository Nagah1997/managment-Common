using _4EPlatform.Domain.View;

namespace _4EPlatform.Application.Features.OperationalReports.StudyParticipationsReport
{
    public class GetStudyParticipationsReportResponse
    {
        public List<SharesKpiViewEntity> KPIs { get; set; } = new List<SharesKpiViewEntity>();
        public List<StudyParticipationsReportDto> Participations { get; set; } = new List<StudyParticipationsReportDto>();
        
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }
}
