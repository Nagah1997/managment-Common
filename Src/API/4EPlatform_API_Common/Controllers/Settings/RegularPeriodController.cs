using _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.Dto;
using _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.GetById;
using _4EPlatform_Common_API.Controllers;


namespace _4EPlatform_API_Common.Controllers.Settings
{

    public class RegularPeriodController : BaseController
    {
        private readonly IMediator _mediator;

        public RegularPeriodController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves a regular period by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the regular period.</param>
        /// <param name="dto">The query parameters used to retrieve the regular period.</param>
        /// <returns>The regular period details.</returns>
        [HttpGet("{Id}")]

        public async Task<Result<RegularPeriodDto>> Get(Guid Id, [FromQuery] GetRegularPeriodByIRequest dto)
        {
            return await _mediator.Send(new GetRegularPeriodByIQuery(dto, Id));
        }

        /// <summary>
        /// Retrieves all regular periods matching the specified request parameters.
        /// </summary>
        /// <param name="request">The request containing filtering and pagination options.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result with the retrieved regular periods.</returns>

        [HttpGet]
        public async Task<Result<GetAllRegularPeriodResponse>> Get([FromQuery] GetAllRegularPeriodRequest request)

             => await _mediator.Send(new GetAllRegularPeriodQuery(request));
    }
}








