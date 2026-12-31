namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Delete
{
    public class DeleteLKTransactionLevelHandler : IRequestHandler<DeleteLKTransactionLevelCommand, Result<DeleteLKTransactionLevelResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteLKTransactionLevelHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Handles the deletion of a transaction level entity identified by the specified command.
        /// </summary>
        /// <param name="request">The command containing the identifier of the transaction level to delete.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the outcome of the delete operation, including a response object.</returns>
        public async Task<Result<DeleteLKTransactionLevelResponse>> Handle(DeleteLKTransactionLevelCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<LKTransactionLevel>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteLKTransactionLevelResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            if (entity.IsSeed)
            {
                return Result<DeleteLKTransactionLevelResponse>.Error(
                _sharedLocalizer["CanNotDeleteAsItAddByAdmin"]);
            }



            entity.State = State.Deleted;
            await _unitOfWork.Repository<LKTransactionLevel>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteLKTransactionLevelResponse>.Success(
                    new DeleteLKTransactionLevelResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }



    }
}
