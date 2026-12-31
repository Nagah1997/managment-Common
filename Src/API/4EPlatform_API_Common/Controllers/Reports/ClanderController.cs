using _4EPlatform.Application.Features.ClanderFeatures;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Reports
{

    public class ClanderController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Retrieves unified calendar items matching the specified query parameters.
        /// </summary>
        /// <param name="request">The query parameters for filtering unified calendar items.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result with the unified calendar items.</returns>

        [HttpGet]
        public async Task<Result<GetClanderResponse>> UnifiedItems(
            [FromQuery] GetClanderQuery request)
            => await _mediator.Send(request);
    }
}
