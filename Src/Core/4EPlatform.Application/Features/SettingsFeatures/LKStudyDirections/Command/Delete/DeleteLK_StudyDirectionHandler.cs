namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Delete
{
    public class DeleteLK_StudyDirectionHandler : IRequestHandler<DeleteLK_StudyDirectionCommand, Result<DeleteLK_StudyDirectionResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteLK_StudyDirectionHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Handles the deletion of a study direction entity identified by the specified command.
        /// </summary>
        /// <param name="request">The command containing the identifier of the study direction to delete.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the deletion was successful, including a response object.</returns>
        public async Task<Result<DeleteLK_StudyDirectionResponse>> Handle(DeleteLK_StudyDirectionCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<LKStudyDirection>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteLK_StudyDirectionResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            //if (entity.IsSeed)
            //{
            //    return Result<DeleteLK_StudyDirectionResponse>.Error(
            //    _sharedLocalizer["CanNotDeleteAsItAddByAdmin"]);
            //}



            entity.State = State.Deleted;
            await _unitOfWork.Repository<LKStudyDirection>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteLK_StudyDirectionResponse>.Success(
                    new DeleteLK_StudyDirectionResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }


    }

}

