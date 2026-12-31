using _4EPlatform.Application.Features.OperationalReports.LegalParticipationsReport;
using _4EPlatform.Application.Features.OperationalReports.StudyParticipationsReport;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Reports
{
    public class ParticipationsReportsController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Generates a report of study participations.
        /// </summary>
        /// <param name="request">The query parameters for retrieving the study participations report.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the report generation.</returns>

        [HttpGet("StudyParticipationsReport")]
        public async Task<Result<GetStudyParticipationsReportResponse>> StudyParticipationsReport([FromQuery] GetStudyParticipationsReportQuery request)
            => await _mediator.Send(request);

        /// <summary>
        /// Retrieves a report of legal participations based on the specified query parameters.
        /// </summary>
        /// <param name="request">The query parameters for the legal participations report.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the legal participations report
        /// response.</returns>

        [HttpGet("LegalParticipationsReport")]
        public async Task<Result<GetLegalParticipationsReportResponse>> LegalParticipationsReport([FromQuery] GetLegalParticipationsReportQuery request)
            => await _mediator.Send(request);

        /// <summary>
        /// Retrieves available filter options for study participations reports.
        /// </summary>
        /// <param name="request">The query parameters used to obtain filter options.</param>
        /// <returns>A task that represents the asynchronous operation, containing the filter options response.</returns>

        [HttpGet("StudyParticipationsReport/FilterOptions")]
        public async Task<Result<StudyParticipationsFilterOptionsResponse>> StudyParticipationsFilterOptions([FromQuery] GetStudyParticipationsFilterOptionsQuery request)
            => await _mediator.Send(request);

        /// <summary>
        /// Retrieves available filter options for the legal participations report.
        /// </summary>
        /// <param name="request">The query parameters for obtaining legal participations filter options.</param>
        /// <returns>A task representing the asynchronous operation that returns the filter options response.</returns>

        [HttpGet("LegalParticipationsReport/FilterOptions")]
        public async Task<Result<LegalParticipationsFilterOptionsResponse>> LegalParticipationsFilterOptions([FromQuery] GetLegalParticipationsFilterOptionsQuery request)
            => await _mediator.Send(request);
    }
}
