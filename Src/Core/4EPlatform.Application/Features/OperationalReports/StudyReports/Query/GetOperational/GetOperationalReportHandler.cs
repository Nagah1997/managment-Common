using _4EPlatform.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetOperational
{
    public class GetOperationalReportHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetOperationalReportQuery, Result<GetOperationalReportResponse>>
    {

        /// <summary>
        /// Retrieves an operational report based on the specified query parameters, including pagination and
        /// aggregation options.
        /// </summary>
        /// <param name="request">The query containing parameters for filtering, pagination, and aggregation.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the operational report retrieval.</returns>

        public async Task<Result<GetOperationalReportResponse>> Handle(GetOperationalReportQuery request, CancellationToken cancellationToken)
        {
            var req = request.Request;
            var pageNumber = req.PageNumber < 1 ? 1 : req.PageNumber;
            var pageSize = req.PageSize < 1 ? 10 : req.PageSize;

            await using var reader = await _unitOfWork.ExecuteStoredProcedureMultiResultAsync(
                "dbo.sp_StudyReports_Operational",
                new SqlParameter("@RoleFilter", (object?)req.RoleFilter ?? DBNull.Value),
                new SqlParameter("@SearchName", (object?)req.SearchName ?? DBNull.Value),
                new SqlParameter("@IsAggregated", req.IsAggregated),
                new SqlParameter("@PageNumber", pageNumber),
                new SqlParameter("@PageSize", pageSize));

            var kpisList = await reader.ReadNextAsync<StudyReportsOperationalKpisDto>();
            var workloadAggregated = await reader.ReadNextAsync<StudyReportsEmployeeWorkloadAggregatedDto>();
            var workloadByRole = await reader.ReadNextAsync<StudyReportsEmployeeWorkloadByRoleDto>();
            var statusDistribution = await reader.ReadNextAsync<StudyReportsStatusDistributionDto>();

            var kpis = kpisList.FirstOrDefault();

            var totalItems = req.IsAggregated
                ? workloadAggregated.FirstOrDefault()?.TotalCount ?? 0
                : workloadByRole.FirstOrDefault()?.TotalCount ?? 0;

            var response = new GetOperationalReportResponse
            {
                TotalStudies = kpis?.TotalStudies ?? 0,
                InProgressCount = kpis?.InProgressCount ?? 0,
                ApprovedWithoutReturnCount = kpis?.ApprovedWithoutReturnCount ?? 0,
                ReturnedStudiesCount = kpis?.ReturnedStudiesCount ?? 0,

                WorkloadAggregated = workloadAggregated,
                WorkloadAggregatedTotalCount = workloadAggregated.FirstOrDefault()?.TotalCount ?? 0,

                WorkloadByRole = workloadByRole,
                WorkloadByRoleTotalCount = workloadByRole.FirstOrDefault()?.TotalCount ?? 0,

                StatusDistribution = statusDistribution,

                PageIndex = pageNumber,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize)
            };

            return Result<GetOperationalReportResponse>.Success(response);
        }
    }
}
