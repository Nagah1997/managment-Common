namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Post
{
    public class PostSettingFilterHandler(IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        IHttpContextAccessor _httpContextAccessor
        )
        : IRequestHandler<InsertSettingFilterCommand, Result<InsertSettingFilterResponse>>
    {
        /// <summary>
        /// Represents the unique identifier of the currently logged-in user.
        /// </summary>
        private readonly Guid _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        public async Task<Result<InsertSettingFilterResponse>> Handle(InsertSettingFilterCommand request, CancellationToken cancellationToken)
        {

            if (request == null)
            {
                return Result<InsertSettingFilterResponse>.Error(
                    _sharedLocalizer["NotFound"]);
            }
            var Params = new InsertFilterValidationParams()
            {
                FilterContext = request.Request.SettingFilterContext,
                FilterName = request.Request.SettingName,
                StringLocalizer = _sharedLocalizer,
                UnitOfWork = _unitOfWork,
                OrgType = request.Request.OrgType,
                UserId = _loggedInUserId
            };
            var Validator = new InsertSettingFilterRequestValidator(Params);

            var Result = await Validator.ValidateAsync(request.Request);

            if (!Result.IsValid)
                return Result<InsertSettingFilterResponse>.Error(new ErrorList(Result.Errors.Select(x => x.ErrorMessage).ToList()));


            var SettingFilters = _unitOfWork.Repository<SettingFilter>()
                .GetAllAsTracking(x => x.State != State.Deleted)
                .ToList();

            var filter = new SettingFilter
            {
                UserId = _loggedInUserId,
                SettingName = request.Request.SettingName,
                IsActive = request.Request.IsActive,
                OrgType = request.Request.OrgType,
                IsSeed = false,
                SettingFilterContext = request.Request.SettingFilterContext,
                Columns = request.Request.Columns?.Select(column => new SettingFilterColumn
                {
                    IsVisible = column.IsVisible,
                    Index = column.Index,
                    NameAr = column.NameAr,
                    NameEn = column.NameEn,
                    IsSeed = false,

                }).ToList() ?? new List<SettingFilterColumn>()
            };

            if (request.Request.IsActive == true)
            {
                var activeFilters = _unitOfWork.Repository<SettingFilter>()
                    .GetAllAsTracking(x => x.State != State.Deleted && x.OrgType == filter.OrgType && x.UserId == filter.UserId && x.SettingFilterContext == filter.SettingFilterContext && x.IsActive == true)
                    .ToList();
                foreach (var activeFilter in activeFilters)
                {
                    activeFilter.IsActive = false;
                    await _unitOfWork.Repository<SettingFilter>().UpdateAsync(activeFilter);
                }
            }


            await _unitOfWork.Repository<SettingFilter>().AddAsync(filter);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<InsertSettingFilterResponse>.Success(
              new InsertSettingFilterResponse() { Id = filter.Id },
              _sharedLocalizer["AddedSuccessfully"]);
        }
    }
}
