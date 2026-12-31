namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Command.Delete
{
    public class DeleteLKIdentityTypeHandler : IRequestHandler<DeleteLKIdentityTypeCommand, Result<DeleteLKIdentityTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteLKIdentityTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Handles the soft deletion of an existing LKIdentityType record.
        /// Sets the State to Deleted without removing the record from the database.
        /// Returns NotFound if the record does not exist.
        /// Returns an error if the record is a seed and cannot be deleted.
        /// </summary>
        /// <param name="request">The command containing the Id of the record to delete.</param>
        /// <param name="cancellationToken">Token to cancel the async operation if needed.</param>
        /// <returns>
        /// Returns <see cref="Result{DeleteLKIdentityTypeResponse}"/> on success,
        /// or an error message if the record was not found or is a seed record.
        /// </returns>
        public async Task<Result<DeleteLKIdentityTypeResponse>> Handle(DeleteLKIdentityTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Models.LookUp.LKIdentityType>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .FirstOrDefault();

            if (entity == null)
                return Result<DeleteLKIdentityTypeResponse>.Error(_sharedLocalizer["NotFound"]);
            if (entity.IsSeed)
                return Result<DeleteLKIdentityTypeResponse>.Error(_sharedLocalizer["CannotDeleteSeed"]);

            entity.State = State.Deleted;
            await _unitOfWork.Repository<Domain.Models.LookUp.LKIdentityType>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            return Result<DeleteLKIdentityTypeResponse>.Success(
                new DeleteLKIdentityTypeResponse(),
                _sharedLocalizer["DeletedSuccessfully"]);
        }
    }
}