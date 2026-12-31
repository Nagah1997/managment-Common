namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Command.Delete
{
    public class DeleteSettingFilterColumnTypeHandler : IRequestHandler<DeleteSettingFilterColumnCommand, Result<DeleteSettingFilterColumnResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteSettingFilterColumnTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Deletes a setting filter column identified by the specified request ID.
        /// </summary>
        /// <param name="request">The command containing the ID of the setting filter column to be deleted.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the delete operation, along with a response object.</returns>

        public async Task<Result<DeleteSettingFilterColumnResponse>> Handle(DeleteSettingFilterColumnCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<SettingFilterColumn>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteSettingFilterColumnResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            if (entity.IsSeed)
            {
                return Result<DeleteSettingFilterColumnResponse>.Error(
                _sharedLocalizer["CanNotUpEditAsItAddByAdmin"]);
            }

            entity.State = State.Deleted;
            await _unitOfWork.Repository<SettingFilterColumn>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteSettingFilterColumnResponse>.Success(
                    new DeleteSettingFilterColumnResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }



    }

}

