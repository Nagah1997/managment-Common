using _4EPlatform.Application.Features.IdentityTypes.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.LkIdentityType.Query.GetById;
using _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Command.Create;
using _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Command.Delete;
using _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Query.GetById;
using _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetSettingFilterById;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Settings
{
    public class LKIdentityTypeController : BaseController
    {
        private readonly IMediator _mediator;

        public LKIdentityTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves a paginated list of LKIdentityType records with optional search filtering.
        /// </summary>
        /// <param name="request">Pagination parameters (PageNumber, PageSize) and optional SearchTerm.</param>
        /// <returns>
        /// Returns <see cref="Result{GetAllLkIdentityTypeResponse}"/> with the paginated list on success,
        /// or an error message if no records were found.
        /// </returns>
        [HttpGet]
        public async Task<Result<GetAllLkIdentityTypeResponse>> Get([FromQuery] GetAllLKIdentityTypeRequest request)
            => await _mediator.Send(new GetLKIdentityTypeQuery(request));

        /// <summary>
        /// Retrieves a single LKIdentityType record by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the LKIdentityType to retrieve.</param>
        /// <returns>
        /// Returns <see cref="Result{GetLkIdentityTypeByIdResponse}"/> with the record on success,
        /// or an error message if the record was not found.
        /// </returns>
        [HttpGet("{Id}")]
        public async Task<Result<GetLkIdentityTypeByIdResponse>> GetLkIdentityById(Guid Id)
            => await _mediator.Send(new GetLKIdentityTypeByIdQuery(Id));

        /// <summary>
        /// Creates a new identity type using the specified request data.
        /// </summary>
        /// <param name="DTO">The request object containing the details of the identity type to create. Cannot be null.</param>
        /// <returns> The task result contains a <see cref="Result{CreateLKIdentityTypeResponse}"/> indicating the outcome of the creation operation.</returns>
        [HttpPost]
        public async Task<Result<CreateLKIdentityTypeResponse>> Post([FromBody] CreateLKIdentityTypeRequest DTO)
            => await _mediator.Send(new CreateLKIdentityTypeCommand(DTO));
       
        /// <summary>
        /// Updates an existing LKIdentityType record by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the LKIdentityType to update.</param>
        /// <param name="DTO">The updated data for the LKIdentityType. Cannot be null.</param>
        /// <returns>
        /// Returns <see cref="Result{UpdateLKIdentityTypeResponse}"/> with the updated record on success,
        /// or an error message if the record was not found or validation failed.
        /// </returns>
        [HttpPut("{Id}")]
        public async Task<Result<UpdateLKIdentityTypeResponse>> Put(Guid Id, [FromBody] UpdateLKIdentityTypeRequest DTO)
            => await _mediator.Send(new UpdateLKIdentityTypeCommand(Id, DTO));

        /// <summary>
        /// Deletes an existing LKIdentityType record by its unique identifier.
        /// Seed records cannot be deleted.
        /// </summary>
        /// <param name="Id">The unique identifier of the LKIdentityType to delete.</param>
        /// <returns>
        /// Returns <see cref="Result{DeleteLKIdentityTypeResponse}"/> on success,
        /// or an error message if the record was not found or is a seed record.
        /// </returns>
        [HttpDelete("{Id}")]
        public async Task<Result<DeleteLKIdentityTypeResponse>> Delete(Guid Id)
            => await _mediator.Send(new DeleteLKIdentityTypeCommand(Id));
    }
}