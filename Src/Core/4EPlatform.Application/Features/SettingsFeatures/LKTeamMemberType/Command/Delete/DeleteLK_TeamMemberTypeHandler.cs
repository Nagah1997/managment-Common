namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Delete
{
    internal class DeleteLK_TeamMemberTypeHandler : IRequestHandler<DeleteLKTeamMemberTypeCommand, Result<DeleteLKTeamMemberTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteLK_TeamMemberTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Handles the deletion of a team member type based on the provided command.
        /// </summary>
        /// <param name="request">The command containing the identifier of the team member type to delete.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the deletion was successful, including a response object.</returns>

        public async Task<Result<DeleteLKTeamMemberTypeResponse>> Handle(DeleteLKTeamMemberTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Models.LookUp.LKTeamMemberType>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteLKTeamMemberTypeResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            if (entity.IsSeed)
            {
                return Result<DeleteLKTeamMemberTypeResponse>.Error(
                _sharedLocalizer["CanNotDeleteAsItAddByAdmin"]);
            }



            entity.State = State.Deleted;
            await _unitOfWork.Repository<Domain.Models.LookUp.LKTeamMemberType>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteLKTeamMemberTypeResponse>.Success(
                    new DeleteLKTeamMemberTypeResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }


    }

}

