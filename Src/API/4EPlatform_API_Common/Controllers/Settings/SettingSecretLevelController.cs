

using _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Delete;
using _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Query.GetById;
using _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Query.GetInfo;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_studies_API.Controllers.v1.Settings
{
    public class SettingSecretLevelController : BaseController
    {
        private readonly IMediator _mediator;

        public SettingSecretLevelController(IMediator mediator)
        {
            _mediator = mediator;
        }


        /// <summary>
        /// Retrieves all secret levels matching the specified request parameters.
        /// </summary>
        /// <param name="request">The parameters used to filter and retrieve secret levels.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result with the list of secret levels.</returns>

        [HttpGet]
        public async Task<Result<GetAllLkSecretLevelResponse>> Get([FromQuery] GetAllLK_SecretLevelRequest request)

            => await _mediator.Send(new GetLK_SecretLevelQuery(request));

        /// <summary>
        /// Creates a new secret level.
        /// </summary>
        /// <param name="DTO">The data required to create the secret level.</param>
        /// <returns>The result of the secret level creation operation.</returns>


        [HttpPost]

        public async Task<Result<PostLK_SecretLevelResponse>> Post([FromBody] PostLK_SecretLevelRequest DTO)

           => await _mediator.Send(new PostLK_SecretLevelCommand(DTO));


        /// <summary>
        /// Retrieves a secret level by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the secret level.</param>
        /// <returns>The result containing the secret level details.</returns>

        [HttpGet("{Id}")]

        public async Task<Result<GetLK_SecretLevelByIdResponse>> Get(Guid Id)
        {
            return await _mediator.Send(new GetLK_SecretLevelByIdQuery(Id));
        }

        /// <summary>
        /// Retrieves secret level information asynchronously.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a Result object with the secret
        /// level information.</returns>

        [HttpGet("GetInfo")]
        public async Task<Result<GetInfoLK_SecretLevelResponse>> GetInfo()

           => await _mediator.Send(new GetInfoLK_SecretLevelQuery());

        /// <summary>
        /// Updates the secret level with the specified identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the secret level to update.</param>
        /// <param name="DTO">The request containing updated secret level information.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the update.</returns>

        [HttpPut("{Id}")]

        public async Task<Result<PutLK_SecretLevelResponse>> Put(Guid Id, [FromBody] PutLK_SecretLevelRequest DTO)

           => await _mediator.Send(new PutLK_SecretLevelCommand(Id, DTO));

        /// <summary>
        /// Deletes the secret level with the specified unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the secret level to delete.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the outcome of the delete
        /// operation.</returns>
        [HttpDelete("{Id}")]
        public async Task<Result<DeleteLLK_SecretLevelResponse>> Delete(Guid Id)

         => await _mediator.Send(new DeleteLK_SecretLevelCommand(Id));


    }
}

