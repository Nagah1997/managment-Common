using _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetAnalytical;
using _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetCumulative;
using _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetCurrentStudies;
using _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetOperational;
using _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetOverview;
using _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetPerformance;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Reports
{
    public class StudyReportsController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Retrieves an overview of study reports.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains the overview response.</returns>

        [HttpGet("Overview")]
        public async Task<Result<GetStudyReportsOverviewResponse>> GetOverview()
            => await _mediator.Send(new GetStudyReportsOverviewQuery());

        /// <summary>
        /// Retrieves current studies matching the specified filter criteria.
        /// </summary>
        /// <param name="request">Parameters used to filter the current studies.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result with the current studies response.</returns>

        [HttpGet("CurrentStudies")]
        public async Task<Result<GetCurrentStudiesResponse>> GetCurrentStudies([FromQuery] GetCurrentStudiesRequest request)
            => await _mediator.Send(new GetCurrentStudiesQuery(request));

        /// <summary>
        /// Retrieves the operational report based on the specified filters.
        /// </summary>
        /// <param name="request">The request containing the filters and parameters for the operational report.</param>
        /// <returns>The operational report result.</returns>

        [HttpGet("Operational")]
        public async Task<Result<GetOperationalReportResponse>> GetOperational([FromQuery] GetOperationalReportRequest request)
            => await _mediator.Send(new GetOperationalReportQuery(request));

        /// <summary>
        /// Retrieves an analytical report based on the specified request parameters.
        /// </summary>
        /// <param name="request">The request containing parameters for generating the analytical report.</param>
        /// <returns>A task that represents the asynchronous operation, containing the analytical report response.</returns>

        [HttpGet("Analytical")]
        public async Task<Result<GetAnalyticalReportResponse>> GetAnalytical([FromQuery] GetAnalyticalReportRequest request)
            => await _mediator.Send(new GetAnalyticalReportQuery(request));

        /// <summary>
        /// Retrieves a performance report based on the specified request parameters.
        /// </summary>
        /// <param name="request">The parameters used to generate the performance report.</param>
        /// <returns>A task that represents the asynchronous operation, containing the performance report result.</returns>

        [HttpGet("Performance")]
        public async Task<Result<GetPerformanceReportResponse>> GetPerformance([FromQuery] GetPerformanceReportRequest request)
            => await _mediator.Send(new GetPerformanceReportQuery(request));

        /// <summary>
        /// Retrieves a cumulative report based on the specified request parameters.
        /// </summary>
        /// <param name="request">The parameters used to filter and specify the cumulative report.</param>
        /// <returns>A task representing the asynchronous operation, containing the cumulative report response.</returns>

        [HttpGet("Cumulative")]
        public async Task<Result<GetCumulativeReportResponse>> GetCumulative([FromQuery] GetCumulativeReportRequest request)
            => await _mediator.Send(new GetCumulativeReportQuery(request));
    }
}
