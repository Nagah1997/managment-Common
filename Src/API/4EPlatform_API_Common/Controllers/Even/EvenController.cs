using _4EPlatform.Application.Features.EvenFeatures.Command.GetAll;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Even
{

    public class EvenController : BaseController
    {
        private IMediator _mediator;

        public EvenController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all even items matching the specified request parameters.
        /// </summary>
        /// <param name="getAllEvenRequest">The parameters for filtering and retrieving even items.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result with the retrieved even items.</returns>

        [HttpGet("AllEven")]
        public async Task<Result<GetAllEvenResponse>> Get([FromQuery] GetAllEvenRequest getAllEvenRequest)
        {
            return await _mediator.Send(new GetAllEvenQuery() { Request = getAllEvenRequest });
        }
    }
}
