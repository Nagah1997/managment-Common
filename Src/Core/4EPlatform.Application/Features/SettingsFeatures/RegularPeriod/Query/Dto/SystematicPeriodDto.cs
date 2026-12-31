
namespace _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.Dto
{
    public class SystematicPeriodDto
    {
        public Guid Id { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public SystematicType SystematicType { get; set; }
        public decimal Percentage { get; set; }
    }
}
