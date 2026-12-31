namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Command.Delete
{
    public class DeleteLk_TemplateDraftTypeHandler : IRequestHandler<DeleteLk_TemplateDraftTypeCommand, Result<DeleteLK_TemplateDraftTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteLk_TemplateDraftTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Asynchronously performs a soft delete on a template draft type by marking its state as deleted.
        /// </summary>
        /// <param name="request">The command containing the ID of the template draft type to delete.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the template draft type was deleted successfully.</returns>
        public async Task<Result<DeleteLK_TemplateDraftTypeResponse>> Handle(DeleteLk_TemplateDraftTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<TemplateDraftType>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteLK_TemplateDraftTypeResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }


            entity.State = State.Deleted;
            await _unitOfWork.Repository<TemplateDraftType>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteLK_TemplateDraftTypeResponse>.Success(
                    new DeleteLK_TemplateDraftTypeResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }



    }

}

