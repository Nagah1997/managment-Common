using _4EPlatform.Infrastrucure.StoredTables;
using _4EPlatForm.Infrastrucure.ResponseDTO;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetOperational
{
    public class GetOperationalReportResponse : ResponsePagination
    {
        public int TotalStudies { get; set; }
        public int InProgressCount { get; set; }
        public int ApprovedWithoutReturnCount { get; set; }
        public int ReturnedStudiesCount { get; set; }
        public List<StudyReportsEmployeeWorkloadAggregatedDto> WorkloadAggregated { get; set; } = new();
        public int WorkloadAggregatedTotalCount { get; set; }

        public List<StudyReportsEmployeeWorkloadByRoleDto> WorkloadByRole { get; set; } = new();
        public int WorkloadByRoleTotalCount { get; set; }

        public List<StudyReportsStatusDistributionDto> StatusDistribution { get; set; } = new();
    }
}
