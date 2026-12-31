namespace _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Commands.Delete
{
    public class DeleteDefaultUserHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<DeleteDefaultUserCommand, Result<DeleteDefaultUserResponse>>
    {

        /// <summary>
        /// Handles the deletion of a default user based on the provided command.
        /// </summary>
        /// <param name="request">The command containing the identifier of the default user to delete.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the delete operation, along with a response object.</returns>

        public async Task<Result<DeleteDefaultUserResponse>> Handle(DeleteDefaultUserCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<DefaultUser>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .FirstOrDefaultAsync();

            if (entity == null)
            {
                return Result<DeleteDefaultUserResponse>.Error(_sharedLocalizer["NotFound"]);
            }
            entity.State = State.Deleted;

            await _unitOfWork.Repository<DefaultUser>().UpdateAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<DeleteDefaultUserResponse>.Success(new DeleteDefaultUserResponse() { }, _sharedLocalizer["DeletedSuccessfully"]);
        }
    }
}