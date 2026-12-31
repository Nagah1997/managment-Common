
using _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Delete;
using _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.Project.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.Project.Query.GetById;
using _4EPlatform.Application.Features.SettingsFeatures.Project.Query.GetInfo;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_studies_API.Controllers.v1.Settings
{

    public class SettingProjectController : BaseController
    {
        private readonly IMediator _mediator;

        public SettingProjectController(IMediator mediator)
        {
            _mediator = mediator;
        }
        /// <summary>
        /// Retrieves all projects matching the specified filter criteria.
        /// </summary>
        /// <param name="request">The parameters used to filter the list of projects.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result with the list of projects.</returns>
        [HttpGet]

        public async Task<Result<GetAllProjectResponse>> Get([FromQuery] GetAllLK_ProjectRequest request)

            => await _mediator.Send(new GetLK_ProjectQuery(request));

        /// <summary>
        /// Creates a new project based on the provided details.
        /// </summary>
        /// <param name="DTO">The request containing the project information.</param>
        /// <returns>A result containing the response for the created project.</returns>
        [HttpPost]
        public async Task<Result<PostLK_ProjectResponse>> Post([FromBody] PostLK_ProjectRequest DTO)

   => await _mediator.Send(new PostLK_ProjectCommand(DTO));

        /// <summary>
        /// Retrieves project information asynchronously.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains the project information query
        /// result.</returns>
        [HttpGet("GetInfo")]
        public async Task<Result<GetInfoLK_LKProjectResponse>> GetInfo()

   => await _mediator.Send(new GetInfoLK_LKProjectQuery());

        /// <summary>
        /// Retrieves a project by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the project.</param>
        /// <returns>The result containing the project details.</returns>

        [HttpGet("{Id}")]
        public async Task<Result<GetLK_ProjectByIdResponse>> Get(Guid Id)
        {
            return await _mediator.Send(new GetLK_ProjectByIdQuery(Id));
        }

        /// <summary>
        /// Updates an existing project with the specified identifier using the provided data.
        /// </summary>
        /// <param name="Id">The unique identifier of the project to update.</param>
        /// <param name="DTO">The data transfer object containing the updated project information.</param>
        /// <returns>A result containing the response of the update operation.</returns>

        [HttpPut("{Id}")]
        public async Task<Result<PutLk_ProjectResponse>> Put(Guid Id, [FromBody] PutLk_ProjectRequest DTO)

           => await _mediator.Send(new PutLK_ProjectCommand(Id, DTO));

        /// <summary>
        /// Deletes the project with the specified unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the project to delete.</param>
        /// <returns>A result containing the outcome of the delete operation.</returns>

        [HttpDelete("{Id}")]
        public async Task<Result<DeleteLK_ProjectResponse>> Delete(Guid Id)

         => await _mediator.Send(new DeleteLk_ProjectCommand(Id));

    }
}

