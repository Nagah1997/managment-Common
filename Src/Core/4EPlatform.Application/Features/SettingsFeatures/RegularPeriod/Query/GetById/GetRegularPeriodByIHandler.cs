
using _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.Dto;


namespace _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.GetById
{
    public class GetRegularPeriodByIHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer) :
        IRequestHandler<GetRegularPeriodByIQuery, Result<RegularPeriodDto>>
    {
        /// <summary>
        /// Retrieves a regular period by its identifier, including associated systematic periods filtered by the
        /// specified search criteria.
        /// </summary>
        /// <param name="request">The query containing the regular period identifier and optional search criteria for systematic periods.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the matching RegularPeriodDto, or an empty RegularPeriodDto if not found.</returns>

        public async Task<Result<RegularPeriodDto>> Handle(GetRegularPeriodByIQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Models.SLA.RegularPeriod>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .Select(x => new RegularPeriodDto()
                {
                    Id = x.Id,
                    NameEn = x.NameEn,
                    NameAr = x.NameAr,
                    CreatedOn = x.CreatedOn,
                    UpdateOn = x.UpdatedOn,
                    PeriodType = x.PeriodType,
                    StudyType = x.StudyType,
                    SystematicPeriodsCount = x.SystematicPeriods.Count,
                    SystematicPeriods = x.SystematicPeriods.Where(sp =>
                    (string.IsNullOrEmpty(request.Request.search)
                    || (sp.NameEn == null || sp.NameEn.Contains(request.Request.search))
                    || sp.NameAr == null || sp.NameAr.Contains(request.Request.search)))
                    .Select(sp => new SystematicPeriodDto()
                    {
                        Id = sp.Id,
                        NameAr = sp.NameAr,
                        NameEn = sp.NameEn,
                        SystematicType = sp.SystematicType,
                        Percentage = sp.Percentage,
                    }).ToList(),
                })
                .FirstOrDefault() ?? new RegularPeriodDto();

            return Result<RegularPeriodDto>.Success(entity, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
