

using _4EPlatform.Domain.Models.SLA;

namespace _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.Dto
{
    public class RegularPeriodDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public StudyType StudyType { get; set; }
        public PeriodType PeriodType { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdateOn { get; set; }
        public int SystematicPeriodsCount { get; set; }
        public  List<SystematicPeriodDto> SystematicPeriods { get; set; } = new List<SystematicPeriodDto>();

    }
}
