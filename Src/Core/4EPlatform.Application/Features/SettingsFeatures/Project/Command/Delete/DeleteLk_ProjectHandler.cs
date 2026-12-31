namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Delete
{
    public class DeleteLk_ProjectHandler : IRequestHandler<DeleteLk_ProjectCommand, Result<DeleteLK_ProjectResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteLk_ProjectHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Handles the deletion of a project identified by the specified command.
        /// </summary>
        /// <param name="request">The command containing the identifier of the project to delete.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the delete operation, along with a response object.</returns>
        public async Task<Result<DeleteLK_ProjectResponse>> Handle(DeleteLk_ProjectCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<LKProject>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteLK_ProjectResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            if (entity.IsSeed)
            {
                return Result<DeleteLK_ProjectResponse>.Error(
                _sharedLocalizer["CanNotDeleteAsItAddByAdmin"]);
            }


            entity.State = State.Deleted;
            await _unitOfWork.Repository<LKProject>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteLK_ProjectResponse>.Success(
                    new DeleteLK_ProjectResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }



    }
}
