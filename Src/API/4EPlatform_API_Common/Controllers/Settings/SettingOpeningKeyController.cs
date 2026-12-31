
using _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Query.GetById;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_studies_API.Controllers.v1.Settings
{

    public class SettingOpeningKeyController : BaseController
    {
        private readonly IMediator _mediator;

        public SettingOpeningKeyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new opening key using the provided request data.
        /// </summary>
        /// <param name="DTO">The request containing information required to create the opening key.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the opening key creation.</returns>

        [HttpPost]
        public async Task<Result<PostOpeningKeyResponse>> Post([FromBody] PostOpeningKeyRequest DTO)

           => await _mediator.Send(new PostOpeningKeyCommand(DTO));

        /// <summary>
        /// Retrieves all opening keys based on the specified query parameters.
        /// </summary>
        /// <param name="request">The query parameters used to filter and retrieve opening keys.</param>
        /// <returns>The result containing the retrieved opening keys.</returns>
        [HttpGet]

        public async Task<Result<GetAllOpeningKeyResponse>> Get([FromQuery] GetAllOpeningKeyRequest request)

          => await _mediator.Send(new GetAllOpeningKeyQuery(request));

        /// <summary>
        /// Updates an existing opening key.
        /// </summary>
        /// <param name="Id">The unique identifier of the opening key.</param>
        /// <param name="DTO">The data used to update the opening key.</param>
        /// <returns>The result of the opening key update operation.</returns>
        [HttpPut("{Id}")]
        public async Task<Result<PutOpeningKeyResponse>> Put(Guid Id, [FromBody] PutOpeningKeyRequest DTO)

           => await _mediator.Send(new PutOpeningKeyCommand(Id, DTO));

        /// <summary>
        /// Retrieves an opening key by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the opening key.</param>
        /// <returns>The result containing the opening key details.</returns>
        [HttpGet("{Id}")]

        public async Task<Result<GetOpeningKeyByIdResponse>> Get(Guid Id)
        {
            return await _mediator.Send(new GetOpeningKeyByIdQuery(Id));
        }

    }
}


