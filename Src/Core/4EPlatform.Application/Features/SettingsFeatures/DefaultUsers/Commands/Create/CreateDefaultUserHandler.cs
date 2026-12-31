namespace _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Commands.Create
{
    public class CreateDefaultUserHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<CreateLkUpdateDefaultUserCommand, Result<CreateDefaultUserResponse>>
    {

        /// <summary>
        /// Creates or updates a default user based on the specified command and returns the result.
        /// </summary>
        /// <param name="request">The command containing details for creating or updating the default user.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the created or updated default user's details.</returns>

        public async Task<Result<CreateDefaultUserResponse>> Handle(CreateLkUpdateDefaultUserCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<DefaultUser>()
                .GetAllAsTracking(x => x.TeamMemberType == request.Request.TeamMemberType && x.OrgType == request.Request.OrgType)
                .FirstOrDefaultAsync(cancellationToken);
            var message = string.Empty;

            if (entity != null)
            {
                entity.UserId = request.Request.UserId;
                await _unitOfWork.Repository<DefaultUser>().UpdateAsync(entity);
                message = _sharedLocalizer["UpdatedSuccessfully"];
            }
            else
            {
                entity = new DefaultUser
                {
                    UserId = request.Request.UserId,
                    TeamMemberType = request.Request.TeamMemberType,
                    OrgType = request.Request.OrgType,
                    MemberWeight = 0
                };
                await _unitOfWork.Repository<DefaultUser>().AddAsync(entity);
                message = _sharedLocalizer["AddedSuccessfully"];
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var response = new CreateDefaultUserResponse
            {
                Id = entity.Id,
                UserId = entity.UserId,

            };

            return Result<CreateDefaultUserResponse>.Success(response, message);
        }
    }
}