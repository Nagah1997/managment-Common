

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.PutActive
{
    public class PostSettingFilterHandler(IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        IHttpContextAccessor _httpContextAccessor)
        : IRequestHandler<EditActiveSettingFilterCommand, Result<EditActiveSettingFilterResponse>>
    {
        private readonly Guid _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

        /// <summary>
        /// Edits the active setting filter based on the provided command.
        /// </summary>
        /// <param name="request">The command containing the details of the setting filter to edit.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the operation along with the response data.</returns>

        public async Task<Result<EditActiveSettingFilterResponse>> Handle(EditActiveSettingFilterCommand request, CancellationToken cancellationToken)
        {

            if (request == null)
            {
                return Result<EditActiveSettingFilterResponse>.Error(
                    _sharedLocalizer["NotFound"]);
            }

            var activeSettingFilter = _unitOfWork.Repository<SettingFilter>()
                .GetAllAsTracking(x => x.State != State.Deleted
                                    && x.Id == request.Id
                                    && x.UserId == _loggedInUserId)
                .FirstOrDefault();

            if (activeSettingFilter == null)
                return Result<EditActiveSettingFilterResponse>.Error(_sharedLocalizer["NotFound"]);

            var filtersToDeactivate = _unitOfWork.Repository<SettingFilter>()
                .GetAllAsTracking(x => x.State != State.Deleted
                                    && x.UserId == _loggedInUserId
                                    && x.OrgType == activeSettingFilter.OrgType
                                    && x.SettingFilterContext == activeSettingFilter.SettingFilterContext
                                    && x.IsActive == true
                                    && x.Id != activeSettingFilter.Id)
                .ToList();

            foreach (var f in filtersToDeactivate)
                f.IsActive = false;

            activeSettingFilter.IsActive = true;

            await _unitOfWork.Repository<SettingFilter>().UpdateRangeAsync(filtersToDeactivate);
            await _unitOfWork.Repository<SettingFilter>().UpdateAsync(activeSettingFilter);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Result<EditActiveSettingFilterResponse>.Success(
              new EditActiveSettingFilterResponse(),
              _sharedLocalizer["UpdateSuccessfully"]);
        }
    }

}
