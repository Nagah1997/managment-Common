using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Delete;
using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Query.GetById;
using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Query.GettAll;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Settings
{


    public class SettingAttachmentTypeController : BaseController
    {
        private readonly IMediator _mediator;

        public SettingAttachmentTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all attachment types matching the specified request parameters.
        /// </summary>
        /// <param name="request">The request containing filtering and pagination options for attachment types.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the retrieval outcome with the
        /// list of attachment types.</returns>

        [HttpGet]
        public async Task<Result<GetAllLkAttachmentTypeResponse>> GetAll([FromQuery] GetAllLKAttachmentTypeRequest request)

            => await _mediator.Send(new GetLKAttachmentTypeQuery(request));

        /// <summary>
        /// Retrieves an attachment type by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the attachment type.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the attachment type retrieval.</returns>
        [HttpGet("{Id}")]
        public async Task<Result<GetLKAttachmentTypeByIdResponse>> Get(Guid Id)
        {
            return await _mediator.Send(new GetLKAttachmentByIdQuery(Id));
        }

        /// <summary>
        /// Creates a new attachment type using the provided request data.
        /// </summary>
        /// <param name="DTO">The request containing details for the attachment type to insert.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the insertion.</returns>

        [HttpPost]
        public async Task<Result<InsertLK_AttachmentTypeResponse>> Post([FromBody] InsertLK_AttachmentTypeRequest DTO)

           => await _mediator.Send(new InsertLKAttachmentType_Command(DTO));

        /// <summary>
        /// Updates an existing attachment type with the specified information.
        /// </summary>
        /// <param name="Id">The unique identifier of the attachment type to update.</param>
        /// <param name="DTO">The data transfer object containing the updated attachment type information.</param>
        /// <returns>A result containing the response of the edit operation.</returns>

        [HttpPut("{Id}")]
        public async Task<Result<EditLK_AttachmentTypeResponse>> Put(Guid Id, [FromBody] EditLK_AttachmentTypeRequest DTO)

     => await _mediator.Send(new EditLK_AttachmentTypeCommand(Id, DTO));


        /// <summary>
        /// Deletes an attachment type by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the attachment type to delete.</param>
        /// <returns>The result of the attachment type deletion operation.</returns>
        [HttpDelete("{Id}")]
        public async Task<Result<DeleteLK_AttachmentTypeResponse>> Delete(Guid Id)

      => await _mediator.Send(new DeleteLk_AttachmentTypeCommand(Id));


    }
}
