
using _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Delete;
using _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Query.GetById;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_studies_API.Controllers.v1.Settings
{
    public class SettingTeamMemberTypeController : BaseController
    {
        private readonly IMediator _mediator;

        public SettingTeamMemberTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }
        /// <summary>
        /// Retrieves all team member types matching the specified filter criteria.
        /// </summary>
        /// <param name="request">The request parameters for filtering team member types.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result with the list of team member
        /// types.</returns>
        [HttpGet]

        public async Task<Result<GetAllLkTeamMemberTypeResponse>> Get([FromQuery] GetAllLKTeamMemberTypeRequest request)

            => await _mediator.Send(new GetLKTeamMemberTypeQuery(request));
        /// <summary>
        /// Creates a new team member type.
        /// </summary>
        /// <param name="DTO">The request containing details for the team member type to create.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the creation.</returns>
        [HttpPost]
        public async Task<Result<PostLKTeamMemberTypeResponse>> Post([FromBody] PostLKTeamMemberTypeRequest DTO)

            => await _mediator.Send(new PostLKTeamMemberTypeCommand(DTO));

        /// <summary>
        /// Retrieves a team member type by unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the team member type.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the team member type retrieval
        /// result.</returns>
        [HttpGet("{Id}")]

        public async Task<Result<GetLKTeamMemberTypeByIdResponse>> Get(Guid Id)
        {
            return await _mediator.Send(new GetLKTeamMemberByIdQuery(Id));
        }
        /// <summary>
        /// Updates the specified team member type with the provided information.
        /// </summary>
        /// <param name="Id">The unique identifier of the team member type to update.</param>
        /// <param name="DTO">The request containing the updated team member type information.</param>
        /// <returns>A result containing the response of the update operation.</returns>
        [HttpPut("{Id}")]
        public async Task<Result<PutLKTeamMemberTypeResponse>> Put(Guid Id, [FromBody] PutLKTeamMemberTypeRequest DTO)

           => await _mediator.Send(new PutLLKTeamMemberTypeCommand(Id, DTO));

        /// <summary>
        /// Deletes a team member type by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the team member type to delete.</param>
        /// <returns>The result of the team member type deletion operation.</returns>


        [HttpDelete("{Id}")]
        public async Task<Result<DeleteLKTeamMemberTypeResponse>> Delete(Guid Id)

         => await _mediator.Send(new DeleteLKTeamMemberTypeCommand(Id));

    }
}



