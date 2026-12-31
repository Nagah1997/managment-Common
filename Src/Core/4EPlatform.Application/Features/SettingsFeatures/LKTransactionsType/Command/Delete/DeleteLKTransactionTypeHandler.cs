namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Delete
{
    public class DeleteLKTransactionTypeHandler : IRequestHandler<DeleteLKTransactionTypeCommand, Result<DeleteLKTransactionTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteLKTransactionTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Handles the deletion of a LKTransactionType entity based on the provided command.
        /// </summary>
        /// <param name="request">The command containing the identifier of the LKTransactionType to delete.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the delete operation was successful, including a response object.</returns>
        public async Task<Result<DeleteLKTransactionTypeResponse>> Handle(DeleteLKTransactionTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<LKTransactionType>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteLKTransactionTypeResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            //if (entity.IsSeed)
            //{
            //    return Result<DeleteLKTransactionTypeResponse>.Error(
            //    _sharedLocalizer["CanNotDeleteAsItAddByAdmin"]);
            //}



            entity.State = State.Deleted;
            await _unitOfWork.Repository<LKTransactionType>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteLKTransactionTypeResponse>.Success(
                    new DeleteLKTransactionTypeResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }




    }
}
