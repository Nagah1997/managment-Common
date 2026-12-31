using _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Query.DTO;
namespace _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Query.GetById
{
    public class GetSystematicPeriodByIdHandler
        : IRequestHandler<GetSystematicPeriodByIdQuery, Result<GetSystematicPeriodByIdDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetSystematicPeriodByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Asynchronously retrieves a systematic period by its identifier.
        /// </summary>
        /// <param name="request">The query containing the identifier of the systematic period.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the systematic period data transfer object.</returns>
        public async Task<Result<GetSystematicPeriodByIdDto>> Handle(GetSystematicPeriodByIdQuery request, CancellationToken cancellationToken)
        {
            var period = await _unitOfWork.Repository<Domain.Models.SLA.SystematicPeriod>()
        .GetAllAsTracking(x => x.Id == request.Id)
        .Select(x => new GetSystematicPeriodByIdDto
        {
            Id = x.Id,
            NameAr = x.NameAr,
            NameEn = x.NameEn,
            SystematicType = x.SystematicType,
            Percentage = x.Percentage,
            RegularPeriodId = x.RegularPeriodId

        })
        .FirstOrDefaultAsync(cancellationToken) ?? new GetSystematicPeriodByIdDto();

            return Result<GetSystematicPeriodByIdDto>.Success(period, _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }
}