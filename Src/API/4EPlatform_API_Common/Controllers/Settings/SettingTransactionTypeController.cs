

using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Delete;
using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Query.GetById;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_studies_API.Controllers.v1.Settings
{
    public class SettingTransactionTypeController : BaseController

    {
        private readonly IMediator _mediator;

        public SettingTransactionTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all transaction types matching the specified request parameters.
        /// </summary>
        /// <param name="request">The parameters for filtering and retrieving transaction types.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the transaction types retrieval
        /// result.</returns>
        [HttpGet]

        public async Task<Result<GetAllLkTransactionTypeResponse>> Get([FromQuery] GetAllLKTransactionTypeRequest request)

            => await _mediator.Send(new GetLKTransactionTypeQuery(request));


        /// <summary>
        /// Retrieves a transaction type by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the transaction type.</param>
        /// <returns>The result containing the transaction type details.</returns>


        [HttpGet("{Id}")]

        public async Task<Result<GetLKTransactionTypeByIdResponse>> Get(Guid Id)
        {
            return await _mediator.Send(new GetLKTransactionTypeByIdQuery(Id));
        }


        /// <summary>
        /// Creates a new transaction type using the provided request data.
        /// </summary>
        /// <param name="DTO">The request containing details for the transaction type to create.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the transaction type creation.</returns>
        [HttpPost]
        public async Task<Result<PostLKTransactionTypeResponse>> Post([FromBody] PostLKTransactionTypeRequest DTO)

           => await _mediator.Send(new PostLKTransactionTypeCommand(DTO));

        /// <summary>
        /// Updates an existing transaction type with the specified information.
        /// </summary>
        /// <param name="Id">The unique identifier of the transaction type to update.</param>
        /// <param name="DTO">The request containing updated transaction type details.</param>
        /// <returns>A result containing the response of the update operation.</returns>
        [HttpPut("{Id}")]

        public async Task<Result<PutLKTransactionTypeResponse>> Put(Guid Id, [FromBody] PutLKTransactionTypeRequest DTO)

           => await _mediator.Send(new PutLKTransactionTypeCommand(Id, DTO));


        /// <summary>
        /// Deletes the transaction type with the specified identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the transaction type to delete.</param>
        /// <returns>A result containing the outcome of the delete operation.</returns>
        [HttpDelete("{Id}")]
        public async Task<Result<DeleteLKTransactionTypeResponse>> Delete(Guid Id)

            => await _mediator.Send(new DeleteLKTransactionTypeCommand(Id));



    }

}

