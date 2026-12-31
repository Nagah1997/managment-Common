using _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetAnalytical;
using _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetBlogsArchiveList;
using _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetOverviewKpis;
using _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetReturnedJudgmentsList;
using _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.OperationalReportStatistics;
using _4EPlatform.Application.Features.OperationalReports.TasksReport;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_JudgmentsManagement_API.Controllers.v1
{

    public class JudgmentReportsController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Retrieves the overview KPIs for judgment reports.
        /// </summary>
        /// <returns>The judgment reports overview KPIs.</returns>

        [HttpGet("OverviewKpis")]
        public async Task<Result<GetJudgmentReportsOverviewKpisResponse>> GetOverviewKpis()
            => await _mediator.Send(new GetJudgmentReportsOverviewKpisQuery());
        /// <summary>
        /// Retrieves the archived blogs list based on the specified filters.
        /// </summary>
        /// <param name="request">The request containing the filters and pagination parameters.</param>
        /// <returns>The archived blogs list.</returns>

        [HttpGet("BlogsArchiveList")]
        public async Task<Result<GetBlogsArchiveListResponse>> GetBlogsArchiveList([FromQuery] GetBlogsArchiveListRequest request)
            => await _mediator.Send(new GetBlogsArchiveListQuery(request));

        /// <summary>
        /// Retrieves statistics for the operational judgment report.
        /// </summary>
        /// <param name="request">The request containing the filters and parameters for the operational report.</param>
        /// <returns>The operational report statistics.</returns>

        [HttpGet("OperationalReportStatistics")]
        public async Task<Result<OperationalReportStatisticsResponse>> OperationalReportStatistics([FromQuery] OperationalReportStatisticsQuery request)
            => await _mediator.Send(request);

        /// <summary>
        /// Retrieves the list of returned judgments based on the specified filters.
        /// </summary>
        /// <param name="request">The request containing the filters and pagination parameters.</param>
        /// <returns>The returned judgments list.</returns>

        [HttpGet("ReturnedJudgmentsList")]
        public async Task<Result<GetReturnedJudgmentsListResponse>> GetReturnedJudgmentsList([FromQuery] GetReturnedJudgmentsListRequest request)
            => await _mediator.Send(new GetReturnedJudgmentsListQuery(request));

        /// <summary>
        /// Retrieves the analytical judgment report based on the specified filters.
        /// </summary>
        /// <param name="request">The request containing the filters and parameters for the analytical report.</param>
        /// <returns>The analytical judgment report.</returns>

        [HttpGet("Analytical")]
        public async Task<Result<GetAnalyticalReportResponse>> GetAnalytical([FromQuery] GetAnalyticalReportRequest request)
            => await _mediator.Send(new GetAnalyticalReportQuery(request));

        //[HttpGet("MembersTasksRepor")]
        //public async Task<Result<GetMembersTasksReportResponse>> MembersTasksRepor([FromQuery] GetMembersTasksReportQuery request)
        //    => await _mediator.Send(request);

        //[HttpGet("StagesTasksReport")]
        //public async Task<Result<GetStagesTasksReportResponse>> StagesTasksReport([FromQuery] GetStagesTasksReportQuery request)
        //   => await _mediator.Send(request);

        /// <summary>
        /// Retrieves the tasks report based on the specified filters.
        /// </summary>
        /// <param name="request">The request containing the filters and parameters for the tasks report.</param>
        /// <returns>The tasks report.</returns>


        [HttpGet("TasksReport")]
        public async Task<Result<GetTasksReportResponse>> TasksReport([FromQuery] GetTasksReportQuery request)
         => await _mediator.Send(request);
    }
}
