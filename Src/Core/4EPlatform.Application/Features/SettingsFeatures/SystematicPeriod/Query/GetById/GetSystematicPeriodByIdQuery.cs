using _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Query.DTO;

namespace _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Query.GetById
{
    public class GetSystematicPeriodByIdQuery : IRequest<Result<GetSystematicPeriodByIdDto>>
    {
        public Guid Id { get; set; }
    }

}


