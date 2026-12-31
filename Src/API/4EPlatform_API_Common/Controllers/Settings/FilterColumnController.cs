using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Command.Delete;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Query.GetById;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Query.GettAll;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Settings
{


    public class FilterColumnController : BaseController
    {
        private readonly IMediator _mediator;

        public FilterColumnController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all entities filtered by the specified organization type.
        /// </summary>
        /// <param name="request">The request containing the organization type criteria.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result with the filtered entities.</returns>

        [HttpGet("GetAllByOrgType")]

        public async Task<Result<GetAllByOrgTypeResponse>> GetAllByOrgType([FromQuery] GetAllByOrgTypeRequest request)

            => await _mediator.Send(new GetAllByOrgTypeQuery(request));

        /// <summary>
        /// Retrieves a setting filter column by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the setting filter column to retrieve.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the setting filter column
        /// retrieval.</returns>
        [HttpGet("{Id}")]
        public async Task<Result<GetSettingFilterColumnByIdResponse>> Get(Guid Id)
        {
            return await _mediator.Send(new GetSettingFilterColumntByIdQuery(Id));
        }

        /// <summary>
        /// Inserts a new setting filter column asynchronously.
        /// </summary>
        /// <param name="DTO">The request containing details for the setting filter column to insert.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the insert action.</returns>

        [HttpPost]
        public async Task<Result<InsertSettingFilterColumnResponse>> Insert([FromForm] InsertSettingFilterColumnRequest DTO)

           => await _mediator.Send(new InsertSettingFilterColumnCommand(DTO));

        /// <summary>
        /// Updates a setting filter column with the specified values.
        /// </summary>
        /// <param name="Id">The unique identifier of the setting filter column to update.</param>
        /// <param name="DTO">The request containing the updated values for the setting filter column.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the outcome of the edit
        /// operation.</returns>

        [HttpPut("{Id}")]
        public async Task<Result<EditSettingFilterColumnResponse>> Edit(Guid Id, [FromBody] EditSettingFilterColumnRequest DTO)
     => await _mediator.Send(new EditSettingFilterColumnCommand(Id, DTO));

        /// <summary>
        /// Deletes the setting filter column with the specified identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the setting filter column to delete.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the outcome of the delete
        /// operation.</returns>

        [HttpDelete("{Id}")]
        public async Task<Result<DeleteSettingFilterColumnResponse>> Delete(Guid Id)
      => await _mediator.Send(new DeleteSettingFilterColumnCommand(Id));


    }
}
