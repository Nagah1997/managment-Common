namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Remove
{
    public class RemoveLKStudyFilterColumnCommandHandler(IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<RemoveLKStudyFilterColumnCommand, Result<RemoveLKStudyFilterColumnResponse>>
    {

        /// <summary>
        /// Removes a study filter column identified by the specified request.
        /// </summary>
        /// <param name="request">The command containing the identifier of the study filter column to be removed.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the removal operation, along with a response object.</returns>

        public async Task<Result<RemoveLKStudyFilterColumnResponse>> Handle(RemoveLKStudyFilterColumnCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Models.LookUp.LKStudyFilterColumn>()
                .GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<RemoveLKStudyFilterColumnResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            entity.State = State.Deleted;

            await _unitOfWork.Repository<Domain.Models.LookUp.LKStudyFilterColumn>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            return Result<RemoveLKStudyFilterColumnResponse>.Success(
                    new RemoveLKStudyFilterColumnResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }
    }
}
