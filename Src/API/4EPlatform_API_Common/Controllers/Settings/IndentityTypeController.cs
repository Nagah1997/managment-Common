using _4EPlatform.Application.Features.IdentityTypes.Query.GetAll;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Settings
{
    public class IndentityTypeController : BaseController
    {
        private readonly IMediator _mediator;

        public IndentityTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all identity types that match the specified query parameters.
        /// </summary>
        /// <param name="request">The request containing filtering and pagination options for identity types.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the identity types retrieval
        /// result.</returns>

        [HttpGet]

        public async Task<Result<GetAllIdentityTypeResponse>> Get([FromQuery] GetAllLIdentityTypeRequest request)

            => await _mediator.Send(new GetAllLIdentityTypeQuery(request));


    }
}
