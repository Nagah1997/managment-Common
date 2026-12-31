using _4EPlatform.Application.Features.VacationsFeatures.Command.DeleteVacation;
using _4EPlatform.Application.Features.VacationsFeatures.Command.EditVacation;
using _4EPlatform.Application.Features.VacationsFeatures.Command.Post;
using _4EPlatform.Application.Features.VacationsFeatures.Query.GetAll;
using _4EPlatform.Application.Features.VacationsFeatures.Query.GetAllUserHaveVacation;
using _4EPlatform.Application.Features.VacationsFeatures.Query.GetByUserId;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_studies_API.Controllers.v1.Vacations
{

    public class VacationsController : BaseController
    {
        private IMediator _mediator;

        public VacationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves a paginated list of users and their vacation information.
        /// </summary>
        /// <param name="request">
        /// Contains the pagination and filtering parameters used to retrieve user vacation data.
        /// </param>
        /// <returns>
        /// A result containing the paginated user vacation response.
        /// </returns>

        [HttpGet("GetAllUsersVacations")]
        public async Task<Result<GetAllUserVacationResponse>> Get([FromQuery] GetAllUserVacationRequest request)
        {
            return await _mediator.Send(new GetAllUserVacationQuery(request));
        }

        /// <summary>
        /// Retrieves all vacations for a specific user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <param name="request">The filtering and pagination parameters.</param>
        /// <returns>The user's vacations with user information and pagination details.</returns>

        [HttpGet("{UerId}")]
        public async Task<Result<GetByUserIdVacationResponse>> GetByUserId(Guid UerId, [FromQuery] GetByUserIdVacationRequest request)
        {
            return await _mediator.Send(new GetByUserIdVacationQuery(request, UerId));
        }


        /// <summary>
        /// Retrieves all users who have at least one vacation.
        /// </summary>
        /// <param name="request">
        /// Contains the filtering and pagination parameters.
        /// </param>
        /// <returns>
        /// A list of users who have vacations.
        /// </returns>

        [HttpGet("GetUsers")]
        public async Task<Result<GetAllUserHaveVacationResponse>> GetUsers([FromQuery] GetAllUserHaveVacationRequest request)
        {
            return await _mediator.Send(new GetAllUserHaveVacationQuery(request));
        }

        /// <summary>
        /// Creates a new vacation for a user.
        /// </summary>
        /// <param name="dto">
        /// Contains the vacation data to be created.
        /// </param>
        /// <returns>
        /// A result containing the identifier of the newly created vacation.
        /// </returns>

        [HttpPost]
        public async Task<Result<InsertVacationsResponse>> Insert([FromForm] InsertVacationsRequest dto)
        {
            return await _mediator.Send(new InsertVacationsCommand(dto));
        }

        /// <summary>
        /// Updates an existing vacation.
        /// </summary>
        /// <param name="request">
        /// Contains the vacation identifier and the new vacation data.
        /// </param>
        /// <returns>
        /// A result indicating whether the vacation was updated successfully.
        /// </returns>

        [HttpPut("EditVacation")]
        public async Task<Result<EditVacationResponse>> EditVacation([FromQuery] EditVacationRequest request)

   => await _mediator.Send(new EditVacationCommand(request));

        /// <summary>
        /// Deletes an existing vacation.
        /// </summary>
        /// <param name="request">
        /// Contains the identifier of the vacation to be deleted.
        /// </param>
        /// <returns>
        /// A result indicating whether the vacation was deleted successfully.
        /// </returns>

        [HttpDelete("DeleteVacation")]
        public async Task<Result<DeleteVacationResponse>> DeleteVacation([FromQuery] DeleteVacationRequest request)

   => await _mediator.Send(new DeleteVacationCommand(request));
    }
}
