namespace _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.Dto
{
    public class GetAllRegularPeriodDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public StudyType StudyType { get; set; }
        public PeriodType PeriodType { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdateOn { get; set; }
        public int SystematicPeriodsCount { get; set; }
    }
}
