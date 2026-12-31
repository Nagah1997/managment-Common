
using _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.Dto;

namespace _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.GetAll
{
    public class GetAllRegularPeriodHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer) : IRequestHandler<GetAllRegularPeriodQuery, Result<GetAllRegularPeriodResponse>>
    {
        /// <summary>
        /// Asynchronously retrieves a filtered list of regular periods based on the specified query criteria.
        /// </summary>
        /// <param name="request">The query containing search criteria for filtering regular periods.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result with the list of regular periods.</returns>

        public async Task<Result<GetAllRegularPeriodResponse>> Handle(GetAllRegularPeriodQuery request, CancellationToken cancellationToken)
        {
            var list = _unitOfWork.Repository<Domain.Models.SLA.RegularPeriod>()
                .GetAllAsTracking(x => (string.IsNullOrEmpty(request.Request.search) || x.NameAr.Contains(request.Request.search)
                || x.NameEn.Contains(request.Request.search)))
                .Select(x => new GetAllRegularPeriodDto()
                {
                    Id = x.Id,
                    NameEn = x.NameEn,
                    NameAr = x.NameAr,
                    CreatedOn = x.CreatedOn,
                    UpdateOn = x.UpdatedOn,
                    PeriodType = x.PeriodType,
                    StudyType = x.StudyType,
                    SystematicPeriodsCount = x.SystematicPeriods.Count,
                })
                .ToList();

            return Result<GetAllRegularPeriodResponse>.Success(new GetAllRegularPeriodResponse { RegularPeriods = list }, _sharedLocalizer[""]);
        }
    }
}
