

using _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Command.Delete;
using _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Query.GetById;
using _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Query.GetInfo;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_studies_API.Controllers.v1.Settings
{
    public class SettingLkUpdateDocumentRequestController : BaseController
    {
        private readonly IMediator _mediator;

        public SettingLkUpdateDocumentRequestController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all update document request records based on the specified query parameters.
        /// </summary>
        /// <param name="request">The query parameters used to filter and retrieve update document requests.</param>
        /// <returns>The result containing the retrieved update document request records.</returns
        [HttpGet]
        public async Task<Result<GetAllUpdateDocumentRequestResponse>> Get([FromQuery] GetAllUpdateDocumentRequestRequest request)

            => await _mediator.Send(new GetLAllLkUpdateDocumentRequestQuery(request));

        /// <summary>
        /// Retrieves an update document request by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the update document request.</param>
        /// <returns>The result containing the update document request details.</returns>


        [HttpGet("{Id}")]

        public async Task<Result<GetLkUpdateDocumentRequestByIdResponse>> Get(Guid Id)
        {
            return await _mediator.Send(new GetLkUpdateDocumentRequestByIdQuery(Id));
        }

        /// <summary>
        /// Retrieves information related to the LK update document request.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a Result with the
        /// GetInfoLkUpdateDocumentRequestResponse.</returns>

        [HttpGet("GetInfo")]
        public async Task<Result<GetInfoLkUpdateDocumentRequestResponse>> GetInfo()

          => await _mediator.Send(new GetInfoLkUpdateDocumentRequestQuery());

        /// <summary>
        /// Handles an HTTP POST request to update a document.
        /// </summary>
        /// <param name="DTO">The request containing the data for the document update.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the update request.</returns>

        [HttpPost]
        public async Task<Result<PostLkUpdateDocumentRequestResponse>> Post([FromBody] PostLkUpdateDocumentRequestRequest DTO)

           => await _mediator.Send(new PostLkUpdateDocumentRequestCommand(DTO));

        /// <summary>
        /// Updates an existing update document request.
        /// </summary>
        /// <param name="Id">The unique identifier of the update document request.</param>
        /// <param name="DTO">The data used to update the document request.</param>
        /// <returns>The result of the update document request operation.</returns>


        [HttpPut("{Id}")]

        public async Task<Result<PutLkUpdateDocumentRequestResponse>> Put(Guid Id, [FromBody] PutLkUpdateDocumentRequestRequest DTO)

           => await _mediator.Send(new PutLkUpdateDocumentRequestCommand(Id, DTO));

        /// <summary>
        /// Deletes an update document request by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the update document request to delete.
        /// </param>
        /// <returns>The result of the update document request deletion operation.</returns>

        [HttpDelete("{Id}")]
        public async Task<Result<DeleteLkUpdateDocumentRequestResponse>> Delete(Guid Id)

            => await _mediator.Send(new DeleteLkUpdateDocumentRequestCommand(Id));



    }
}
