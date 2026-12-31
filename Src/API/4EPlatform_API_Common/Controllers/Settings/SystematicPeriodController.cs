

using _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Query.DTO;
using _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Query.GetById;
using _4EPlatform_Common_API.Controllers;


namespace _4EPlatform_API_Common.Controllers.Settings
{

    public class SystematicPeriodController : BaseController
    {
        private readonly IMediator _mediator;

        public SystematicPeriodController(IMediator mediator)
        {
            _mediator = mediator;
        }
        /// <summary>
        /// Updates an existing systematic period with the specified data.
        /// </summary>
        /// <param name="Id">The unique identifier of the systematic period to update.</param>
        /// <param name="DTO">The request containing updated systematic period information.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the outcome of the update
        /// operation.</returns>
        [HttpPut("{Id}")]

        public async Task<Result<UpdateSystematicPeriodResponse>> Put(Guid Id, [FromBody] UpdateSystematicPeriodRequest DTO)
                => await _mediator.Send(new UpdateSystematicPeriodCommand(DTO, Id));


        /// <summary>
        /// Retrieves a systematic period by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the systematic period to retrieve.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the systematic period retrieval.</returns>
        [HttpGet("{Id}")]

        public async Task<Result<GetSystematicPeriodByIdDto>> Get(Guid Id)
        {
            return await _mediator.Send(new GetSystematicPeriodByIdQuery() { Id = Id });
        }
    }
}



