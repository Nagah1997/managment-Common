namespace _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Query.DTO
{
    public class GetSystematicPeriodByIdDto
    {
        public Guid Id { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public SystematicType SystematicType { get; set; }
        public decimal Percentage { get; set; }
        public Guid RegularPeriodId { get; set; }


    }
}