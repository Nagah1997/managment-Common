using _4EPlatform.Application.Services.SecretLevelDependencyChecker;

namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Delete
{
    public class DeleteLK_SecretLevelHandler : IRequestHandler<DeleteLK_SecretLevelCommand, Result<DeleteLLK_SecretLevelResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ISecretLevelDependencyChecker _dependencyChecker;

        public DeleteLK_SecretLevelHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, ISecretLevelDependencyChecker dependencyChecker)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _dependencyChecker = dependencyChecker;
        }

        /// <summary>
        /// Handles the deletion of a secret level entity based on the provided command.
        /// </summary>
        /// <param name="request">The command containing the identifier of the secret level to be deleted.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the deletion operation, along with a response object.</returns>
        public async Task<Result<DeleteLLK_SecretLevelResponse>> Handle(DeleteLK_SecretLevelCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<LKSecretLevel>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity is null)
            {
                return Result<DeleteLLK_SecretLevelResponse>.Error(
                    _sharedLocalizer["NotFound"]);
            }

            if (entity.IsSeed)
            {
                return Result<DeleteLLK_SecretLevelResponse>.Error(
                    _sharedLocalizer["CanNotDeleteAsItAddByAdmin"]);
            }

            var dependencyResult = await _dependencyChecker.CheckDependenciesAsync(entity.Id, cancellationToken);

            // Prevent deletion if any error occurred during dependency check
            if (dependencyResult.HasError)
            {
                return Result<DeleteLLK_SecretLevelResponse>.Error(
                    _sharedLocalizer["ErrorOccurredWhileCheckingDependencies"]);
            }

            if (dependencyResult.IsUsed)
            {
                return Result<DeleteLLK_SecretLevelResponse>.Error(
                    _sharedLocalizer["CanNotDeleteAsItBeingUsed"]);
            }

            entity.State = State.Deleted;
            await _unitOfWork.Repository<LKSecretLevel>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            return Result<DeleteLLK_SecretLevelResponse>.Success(
                new DeleteLLK_SecretLevelResponse(),
                _sharedLocalizer["DeletedSuccessfully"]);
        }
    }
}

