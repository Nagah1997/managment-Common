using _4EPlatform.Application.Features.OperationalReports.LegallReport.CaseNewsPaper;
using _4EPlatform.Application.Features.OperationalReports.LegallReport.Cases;
using _4EPlatform.Application.Features.OperationalReports.LegallReport.ExecutionCases;
using _4EPlatform.Application.Features.OperationalReports.LegallReport.Judgment;
using _4EPlatform.Application.Features.OperationalReports.LegallReport.Session;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Reports
{
    public class CaseController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Retrieves a report containing case information based on the specified filters.
        /// </summary>
        /// <param name="request">The request containing the filters and parameters used to generate the case report.</param>
        /// <returns>The case report result.</returns>
        [HttpGet]
        public async Task<Result<CaseReportResponse>> GetCasesReort(
            [FromQuery] CaseReportQuery request)
            => await _mediator.Send(request);


        /// <summary>
        /// Retrieves a report containing session information based on the specified filters.
        /// </summary>
        /// <param name="request">The request containing the filters and parameters used to generate the session report.</param>
        /// <returns>The session report result.</returns>
        [HttpGet("SessionReport")]
        public async Task<Result<SessionReportResponse>> SessionReport(
            [FromQuery] SessionReportQuery request)
            => await _mediator.Send(request);


        /// <summary>
        /// Retrieves a report containing execution case information based on the specified filters.
        /// </summary>
        /// <param name="request">The request containing the filters and parameters used to generate the execution report.</param>
        /// <returns>The execution report result.</returns>
        [HttpGet("ExecutionReport")]
        public async Task<Result<ExecutionReportResponse>> ExecutionReport(
            [FromQuery] ExecutionReportQuery request)
            => await _mediator.Send(request);


        /// <summary>
        /// Retrieves a report containing case newspaper information based on the specified filters.
        /// </summary>
        /// <param name="request">The request containing the filters and parameters used to generate the case newspaper report.</param>
        /// <returns>The case newspaper report result.</returns>
        [HttpGet("CaseNewsPaperReport")]
        public async Task<Result<CaseNewsPaperResponse>> CaseNewsPaperReport(
            [FromQuery] CaseNewsPaperQuery request)
            => await _mediator.Send(request);


        /// <summary>
        /// Retrieves a report containing judgment information based on the specified filters.
        /// </summary>
        /// <param name="request">The request containing the filters and parameters used to generate the judgment report.</param>
        /// <returns>The judgment report result.</returns>
        [HttpGet("JudgmentReport")]
        public async Task<Result<JudgmentReortResponse>> JudgmentReport(
            [FromQuery] JudgmentReportQuery request)
            => await _mediator.Send(request);
    }
}
