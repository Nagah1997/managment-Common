namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Query.GettAll
{
    internal class GetAllByOrgTypeHandler : IRequestHandler<GetAllByOrgTypeQuery, Result<GetAllByOrgTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetAllByOrgTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves a paginated list of setting filter columns for a specified organization type and filter context.
        /// </summary>
        /// <param name="request">The query containing organization type and filter context information.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the paginated response with setting filter columns.</returns>

        public async Task<Result<GetAllByOrgTypeResponse>> Handle(GetAllByOrgTypeQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<SettingFilter>()
                .GetAllAsTracking(x => x.OrgType == request.requestdto.OrgType && x.SettingFilterContext == request.requestdto.SettingFilterContext && x.IsSeed == true && x.State != State.Deleted,

                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).SelectMany(o => o.Columns).Where(s => s.IsSeed == true && s.State != State.Deleted).Select(x => new GetAllSettingFilterColumnDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    Index = x.Index,
                    IsVisible = x.IsVisible,
                    SettingFilterId = x.SettingFilterId

                }).OrderBy(x => x.Index).ToListAsync();




            var response = new GetAllByOrgTypeResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = list.Count(),
                dto = list

            };

            return Result<GetAllByOrgTypeResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }


    }
}


