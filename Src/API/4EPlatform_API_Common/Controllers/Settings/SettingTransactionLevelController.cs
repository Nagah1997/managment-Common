

using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Delete;
using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Put;
using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetAll;
using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetById;
using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetInfo;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_studies_API.Controllers.v1.Settings
{

    public class SettingTransactionLevelController : BaseController

    {
        private readonly IMediator _mediator;

        public SettingTransactionLevelController(IMediator mediator)
        {
            _mediator = mediator;
        }
        /// <summary>
        /// Retrieves all transaction levels matching the specified filter criteria.
        /// </summary>
        /// <param name="request">The request containing parameters to filter transaction levels.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the transaction levels retrieval
        /// result.</returns>
        [HttpGet]

        public async Task<Result<GetAllLkTransactionLevelResponse>> Get([FromQuery] GetAllLKTransactionLevelRequest request)

            => await _mediator.Send(new GetLKTransactionLevelQuery(request));

        /// <summary>
        /// Retrieves a transaction level by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the transaction level to retrieve.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the transaction level retrieval.</returns>
        [HttpGet("{Id}")]

        public async Task<Result<GetLKTransactionLevelByIdResponse>> Get(Guid Id)
        {
            return await _mediator.Send(new GetLKTransactionLevelByIdQuery(Id));
        }
        /// <summary>
        /// Retrieves transaction level information asynchronously.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation, containing the result with transaction level information.</returns>
        [HttpGet("GetInfo")]
        public async Task<Result<GetInfoLK_TransactionLevelResponse>> GetInfo()

          => await _mediator.Send(new GetInfoLK_TransactionLevelQuery());

        /// <summary>
        /// Creates a new transaction level request.
        /// </summary>
        /// <param name="DTO">The request data for the transaction level.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the transaction level response.</returns>
        [HttpPost]
        public async Task<Result<PostLKTransactionLevelResponse>> Post([FromBody] PostLKTransactionLevelRequest DTO)

           => await _mediator.Send(new PostLKTransactionLevelCommand(DTO));

        /// <summary>
        /// Updates a transaction level with the specified identifier and request data.
        /// </summary>
        /// <param name="Id">The unique identifier of the transaction level to update.</param>
        /// <param name="DTO">The request containing updated transaction level information.</param>
        /// <returns>A result containing the response of the update operation.</returns>
        [HttpPut("{Id}")]

        public async Task<Result<PutLKTransactionLevelResponse>> Put(Guid Id, [FromBody] PutLKTransactionLevelRequest DTO)

           => await _mediator.Send(new PutLKTransactionLevelCommand(Id, DTO));
        /// <summary>
        /// Deletes the transaction level identified by the specified unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the transaction level to delete.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the outcome of the delete
        /// operation.</returns>
        [HttpDelete("{Id}")]
        public async Task<Result<DeleteLKTransactionLevelResponse>> Delete(Guid Id)

            => await _mediator.Send(new DeleteLKTransactionLevelCommand(Id));



    }
}

