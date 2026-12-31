namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Put
{
    public class PostSettingFilterHandler(IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<EditSettingFilterCommand, Result<EditSettingFilterResponse>>
    {

        /// <summary>
        /// Edits an existing setting filter based on the provided command.
        /// </summary>
        /// <param name="request">The command containing the details for the setting filter to be edited.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the edit operation, along with a response object if
        /// successful.</returns>

        public async Task<Result<EditSettingFilterResponse>> Handle(EditSettingFilterCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
                return Result<EditSettingFilterResponse>.Error(_sharedLocalizer["NotFound"]);

            var studyFilter = _unitOfWork.Repository<SettingFilter>()
                .GetAllAsTracking()
                .FirstOrDefault(x => x.State != State.Deleted && x.Id == request.Id);

            if (studyFilter == null)
                return Result<EditSettingFilterResponse>.Error(_sharedLocalizer["NotFound"]);
            if (studyFilter.IsSeed)
            {
                return Result<EditSettingFilterResponse>.Error(
               _sharedLocalizer["CanNotUpEditAsItAddByAdmin"]);
            }
            studyFilter.SettingName = request.Request.SettingName;
            studyFilter.IsActive = request.Request.IsActive;
            studyFilter.SettingFilterContext = request.Request.SettingFilterContext;
            studyFilter.UserId = request.Request.UserId;
            var oldColumns = studyFilter.Columns.ToList();
            await _unitOfWork.Repository<SettingFilterColumn>().RemoveRange(oldColumns); // أو الـ method المناسبة في الـ Repository بتاعك
            studyFilter.Columns?.Clear();
            studyFilter.Columns = request.Request.Columns?.Select(column => new SettingFilterColumn
            {
                SettingFilterId = studyFilter.Id,
                IsVisible = column.IsVisible,
                Index = column.Index,
                NameAr = column.NameAr,
                NameEn = column.NameEn,
                IsSeed = false,
            }).ToList() ?? new List<SettingFilterColumn>();

            if (request.Request.IsActive == true)
            {
                var activeFilters = _unitOfWork.Repository<SettingFilter>()
                    .GetAllAsTracking(x => x.State != State.Deleted && x.UserId == studyFilter.UserId && x.OrgType == studyFilter.OrgType && x.SettingFilterContext == studyFilter.SettingFilterContext && x.IsActive == true && x.Id != studyFilter.Id)
                    .ToList();
                foreach (var activeFilter in activeFilters)
                {
                    activeFilter.IsActive = false;
                    await _unitOfWork.Repository<SettingFilter>().UpdateAsync(activeFilter);
                }
            }

            await _unitOfWork.Repository<SettingFilter>().UpdateAsync(studyFilter);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<EditSettingFilterResponse>.Success(
                new EditSettingFilterResponse(),
                _sharedLocalizer["UpdateSuccessfully"]);
        }
    }
}