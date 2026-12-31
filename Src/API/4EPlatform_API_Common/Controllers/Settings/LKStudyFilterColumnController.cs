using _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Edit;
using _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Insert;
using _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Remove;
using _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Queries.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Queries.GetById;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Settings
{
    public class LKStudyFilterColumnController : BaseController
    {
        private readonly IMediator _mediator;

        public LKStudyFilterColumnController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all study filter columns asynchronously.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a Result object with the study
        /// filter column data.</returns>

        [HttpGet]

        public async Task<Result<GetAllLKStudyFilterColumnResponse>> Get()
            => await _mediator.Send(new GetAllLKStudyFilterColumnQuery());

        /// <summary>
        /// Retrieves a study filter column by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the study filter column to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the retrieval operation.</returns>

        [HttpGet("{Id}")]

        public async Task<Result<GetStudyFilterColumnByIdResponse>> Get(Guid Id)
        {
            return await _mediator.Send(new GetStudyFilterColumnByIdQuery(Id));
        }

        /// <summary>
        /// Inserts a new study filter column.
        /// </summary>
        /// <param name="DTO">The request containing details of the study filter column to insert.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the insert operation.</returns>

        [HttpPost]
        public async Task<Result<InsertLKStudyFilterColumnResponse>> Post([FromBody] InsertLKStudyFilterColumnRequest DTO)

           => await _mediator.Send(new InsertLKStudyFilterColumnCommand(DTO));

        /// <summary>
        /// Updates an existing study filter column.
        /// </summary>
        /// <param name="Id">The unique identifier of the study filter column.</param>
        /// <param name="DTO">The data used to update the study filter column.</param>
        /// <returns>The result of the study filter column update operation.</returns>

        [HttpPut("{Id}")]

        public async Task<Result<EditLKStudyFilterColumnResponse>> Put(Guid Id, [FromBody] EditLKStudyFilterColumnRequest DTO)

           => await _mediator.Send(new EditLKStudyFilterColumnCommand(Id, DTO));


        /// <summary>
        /// Deletes a study filter column identified by the specified unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the study filter column to delete.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the removal.</returns>

        [HttpDelete("{Id}")]
        public async Task<Result<RemoveLKStudyFilterColumnResponse>> Delete(Guid Id)

            => await _mediator.Send(new RemoveLKStudyFilterColumnCommand(Id));
    }
}
