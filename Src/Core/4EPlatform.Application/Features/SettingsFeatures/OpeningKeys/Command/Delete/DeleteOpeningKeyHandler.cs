using _4EPlatform.Domain;

namespace _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Command.Delete
{
    public class DeleteOpeningKeyHandler : IRequestHandler<DeleteOpeningKeyCommand, Result<DeleteOpeningKeyResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteOpeningKeyHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Asynchronously deletes an opening key by marking its state as deleted.
        /// </summary>
        /// <param name="request">The command containing the opening key ID to delete.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the opening key was deleted successfully.</returns>
        public async Task<Result<DeleteOpeningKeyResponse>> Handle(DeleteOpeningKeyCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<OpeningKey>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteOpeningKeyResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }




            entity.State = State.Deleted;
            await _unitOfWork.Repository<OpeningKey>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteOpeningKeyResponse>.Success(
                    new DeleteOpeningKeyResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }


    }
}
