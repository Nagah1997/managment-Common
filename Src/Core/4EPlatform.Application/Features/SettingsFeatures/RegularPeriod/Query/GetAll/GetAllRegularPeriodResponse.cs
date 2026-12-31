using _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.Dto;

namespace _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.GetAll
{
    public class GetAllRegularPeriodResponse
    {
       public List<GetAllRegularPeriodDto> RegularPeriods { get; set; } = new List<GetAllRegularPeriodDto>();
    }
}
