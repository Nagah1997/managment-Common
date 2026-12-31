namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Delete
{
    public class DeleteLk_AttachmentTypeHandler : IRequestHandler<DeleteLk_AttachmentTypeCommand, Result<DeleteLK_AttachmentTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteLk_AttachmentTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Handles the deletion of a specified attachment type by marking it as deleted and committing the changes.
        /// </summary>
        /// <param name="request">The command containing the ID of the attachment type to delete.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the delete operation, along with a response object.</returns>
        public async Task<Result<DeleteLK_AttachmentTypeResponse>> Handle(DeleteLk_AttachmentTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<LkAttachmentType>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteLK_AttachmentTypeResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }


            entity.State = State.Deleted;
            await _unitOfWork.Repository<LkAttachmentType>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteLK_AttachmentTypeResponse>.Success(
                    new DeleteLK_AttachmentTypeResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }



    }

}

