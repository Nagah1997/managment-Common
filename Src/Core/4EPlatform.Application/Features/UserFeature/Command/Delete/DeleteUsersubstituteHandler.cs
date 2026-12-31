using _4EPlatform.Domain.Models.User;

namespace _4EPlatform.Application.Features.UserFeature.Command.Delete
{
    public class DeleteUsersubstituteHandler : IRequestHandler<DeleteUsersubstituteCommand, Result<DeleteUsersubstituteResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteUsersubstituteHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Deletes a user substitute identified by the specified command.
        /// </summary>
        /// <param name="request">The command containing the identifier of the user substitute to delete.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the delete operation, along with a response object.</returns>

        public async Task<Result<DeleteUsersubstituteResponse>> Handle(DeleteUsersubstituteCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Usersubstitute>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteUsersubstituteResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }


            entity.State = State.Deleted;
            await _unitOfWork.Repository<Usersubstitute>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteUsersubstituteResponse>.Success(
            new DeleteUsersubstituteResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }



    }

}


