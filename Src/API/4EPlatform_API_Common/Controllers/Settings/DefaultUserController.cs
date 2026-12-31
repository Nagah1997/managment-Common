using _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Commands.Create;
using _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Commands.Delete;
using _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Query.GetAll;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Settings
{

    public class DefaultUserController : BaseController

    {
        private IMediator _mediator;
        public DefaultUserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Deletes the user with the specified unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the user to delete.</param>
        /// <returns>An IActionResult indicating the outcome of the operation.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteDefaultUserCommand(id));

            return Ok(response);
        }

        /// <summary>
        /// Retrieves a list of default users based on the specified query parameters.
        /// </summary>
        /// <param name="Dto">The request parameters for filtering and retrieving default users.</param>
        /// <returns>An IActionResult containing the response with the list of default users.</returns>

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetAllDefaultUserRequest Dto)
        {


            var response = await _mediator.Send(new GetAllDefaultUserQuery()
            {
                Request = Dto
            });

            return Ok(response);
        }

        /// <summary>
        /// Creates a default user using the provided request data.
        /// </summary>
        /// <param name="DTO">The request data for creating a default user.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the create operation.</returns>

        [HttpPost]
        public async Task<Result<Result<CreateDefaultUserResponse>>> Create([FromBody] CreateDefaultUserRequest DTO)

            => await _mediator.Send(new CreateLkUpdateDefaultUserCommand { Request = DTO });
    }
}

