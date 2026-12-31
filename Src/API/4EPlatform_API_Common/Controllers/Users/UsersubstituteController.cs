using _4EPlatform.Application.Features.UserFeature.Command.Delete;
using _4EPlatform.Application.Features.UserFeature.Command.Post;
using _4EPlatform.Application.Features.UserFeature.GetAll;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Users
{
    public class UsersubstituteController : BaseController
    {
        private readonly IMediator _mediator;

        public UsersubstituteController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new user substitute.
        /// </summary>
        /// <param name="DTO">The request containing the user substitute data.</param>
        /// <returns>The result of the user substitute creation operation.</returns>

        [HttpPost]
        public async Task<Result<InsertUsersubstituteResponse>> Post([FromBody] InsertUsersubstituteRequest DTO)

          => await _mediator.Send(new InsertUsersubstituteCommand(DTO));

        /// <summary>
        /// Retrieves user substitutes matching the specified request parameters.
        /// </summary>
        /// <param name="request">The parameters for filtering and retrieving user substitutes.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result with the list of user substitutes.</returns>

        [HttpGet]
        public async Task<Result<GetAllUsersubstituteResponse>> Get([FromQuery] GetAllUsersubstituteRequest request)

           => await _mediator.Send(new GetAllUsersubstituteQuery(request));

        /// <summary>
        /// Deletes the user substitute with the specified identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the user substitute to delete.</param>
        /// <returns>A result containing the outcome of the delete operation.</returns>

        [HttpDelete("{Id}")]
        public async Task<Result<DeleteUsersubstituteResponse>> Delete(Guid Id)

              => await _mediator.Send(new DeleteUsersubstituteCommand(Id));
    }
}

