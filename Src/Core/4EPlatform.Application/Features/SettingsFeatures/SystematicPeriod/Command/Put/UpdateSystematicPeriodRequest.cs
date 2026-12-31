

namespace _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Command.Put
{
    public class UpdateSystematicPeriodRequest
    {

        public Guid RegularPeriodId { get; set; }
        [PreventInjection]
        public string? NameAr { get; set; }
        [PreventInjection]
        public string? NameEn { get; set; }
        public SystematicType SystematicType { get; set; }
        public decimal Percentage { get; set; }
    }
}
