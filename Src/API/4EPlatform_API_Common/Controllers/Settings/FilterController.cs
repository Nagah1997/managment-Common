using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.PutActive;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetRisksFilterByUserId;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetSettingFilterById;
using _4EPlatform_Common_API.Controllers;
using Domain.Enums;

namespace _4EPlatform_studies_API.Controllers.v1.Settings
{

    public class FilterController : BaseController
    {
        private IMediator _mediator;

        public FilterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Inserts a new setting filter using the provided request data.
        /// </summary>
        /// <param name="dto">The request data for the setting filter to insert.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the insert action.</returns>

        [HttpPost]
        public async Task<Result<InsertSettingFilterResponse>> Insert([FromForm] InsertSettingFilterRequestDto dto)
        {
            return await _mediator.Send(new InsertSettingFilterCommand(dto));
        }

        /// <summary>
        /// Updates a setting filter with the specified values.
        /// </summary>
        /// <param name="Id">The unique identifier of the setting filter to update.</param>
        /// <param name="dto">The data transfer object containing the updated setting filter information.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the edit operation.</returns>

        [HttpPut]
        public async Task<Result<EditSettingFilterResponse>> Edit(Guid Id, [FromBody] EditSettingFilterRequestDto dto)
        {
            return await _mediator.Send(new EditSettingFilterCommand(dto, Id));
        }

        /// <summary>
        /// Updates the active studies filter with the specified identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the active studies filter to update.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the outcome of the edit
        /// operation.</returns>

        [HttpPut("ActiveStudiesFilter")]
        public async Task<Result<EditActiveSettingFilterResponse>> Edit(Guid Id)
        {
            return await _mediator.Send(new EditActiveSettingFilterCommand(Id));
        }

        /// <summary>
        /// Retrieves a setting filter for a specified user.
        /// </summary>
        /// <param name="UserId">The unique identifier of the user.</param>
        /// <param name="OrgType">The organization type associated with the user.</param>
        /// <param name="settingFilterContext">The context used to filter settings.</param>
        /// <param name="IsActive">Indicates whether to include only active settings.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the setting filter retrieval.</returns>

        [HttpGet("GetFilterByUserId/{UserId}")]
        public async Task<Result<GetSettingFilterByUserIdResponse>> GetSettingFilterByUserId(Guid UserId, OrgType OrgType, SettingFilterContext settingFilterContext, bool? IsActive)
        {
            return await _mediator.Send(new GetSettingFilterByUserIdQuery(UserId, OrgType, settingFilterContext, IsActive));
        }

        /// <summary>
        /// Retrieves a setting filter by its unique identifier.    
        /// </summary>
        /// <param name="Id">The unique identifier of the setting filter to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the setting filter retrieval.</returns>

        [HttpGet("GetFilterById/{Id}")]
        public async Task<Result<GetSettingFilterByIdResponse>> GetSettingFilterById(Guid Id)
        {
            return await _mediator.Send(new GetSettingFilterByIdQuery(Id));
        }

    }
}


