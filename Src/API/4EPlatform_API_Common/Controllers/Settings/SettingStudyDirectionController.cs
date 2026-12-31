

using _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Delete;
using _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Query.GetById;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_studies_API.Controllers.v1.Settings
{
    public class SettingStudyDirectionController : BaseController
    {
        private readonly IMediator _mediator;

        public SettingStudyDirectionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all study directions matching the specified filter criteria.
        /// </summary>
        /// <param name="request">The request containing parameters for filtering study directions.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the query result for study
        /// directions.</returns>

        [HttpGet]

        public async Task<Result<GetAllLkStudyDirectionResponse>> Get([FromQuery] GetAllLK_StudyDirectionRequest request)

            => await _mediator.Send(new GetLK_StudyDirectionQuery(request));

        /// <summary>
        /// Retrieves a study direction by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the study direction to retrieve.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the study direction retrieval.</returns>

        [HttpGet("{Id}")]

        public async Task<Result<GetLK_StudyDirectionByIdResponse>> Get(Guid Id)
        {
            return await _mediator.Send(new GetLK_StudyDirectionByIdQuery(Id));
        }

        /// <summary>
        /// Creates a new study direction using the provided request data.
        /// </summary>
        /// <param name="DTO">The request containing details for the study direction to create.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the creation request.</returns>

        [HttpPost]
        public async Task<Result<PostLK_StudyDirectionResponse>> Post([FromBody] PostLK_StudyDirectionRequest DTO)

           => await _mediator.Send(new PostLK_StudyDirectionCommand(DTO));

        /// <summary>
        /// Updates an existing study direction.
        /// </summary>
        /// <param name="Id">The unique identifier of the study direction.</param>
        /// <param name="DTO">The data used to update the study direction.</param>
        /// <returns>The result of the study direction update operation.</returns>

        [HttpPut("{Id}")]
        public async Task<Result<PutLK_StudyDirectionResponse>> Put(Guid Id, [FromBody] PutLK_StudyDirectionRequest DTO)

           => await _mediator.Send(new PutLK_StudyDirectionCommand(Id, DTO));

        /// <summary>
        /// Deletes the study direction with the specified unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the study direction to delete.</param>
        /// <returns>A result containing the outcome of the delete operation.</returns>

        [HttpDelete("{Id}")]
        public async Task<Result<DeleteLK_StudyDirectionResponse>> Delete(Guid Id)

            => await _mediator.Send(new DeleteLK_StudyDirectionCommand(Id));



    }

}

