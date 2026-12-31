namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Command.Delete
{
    public class DeleteLkUpdateDocumentRequestHandler : IRequestHandler<DeleteLkUpdateDocumentRequestCommand, Result<DeleteLkUpdateDocumentRequestResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteLkUpdateDocumentRequestHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Handles the deletion of a document request identified by the specified command. 
        /// </summary>
        /// <param name="request">The command containing the identifier of the document request to delete.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the deletion operation, along with a response object.</returns>

        public async Task<Result<DeleteLkUpdateDocumentRequestResponse>> Handle(DeleteLkUpdateDocumentRequestCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<LkUpdateDocumentRequest>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteLkUpdateDocumentRequestResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            if (entity.FromSeed)
            {
                return Result<DeleteLkUpdateDocumentRequestResponse>.Error(
                _sharedLocalizer["CanNotDeleteAsItAddByAdmin"]);
            }


            entity.State = State.Deleted;
            await _unitOfWork.Repository<LkUpdateDocumentRequest>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteLkUpdateDocumentRequestResponse>.Success(
                    new DeleteLkUpdateDocumentRequestResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }


    }
}


