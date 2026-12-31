

namespace _4EPlatform.Domain.Models.SLA
{
    public class RegularPeriod : AuditEntity<Guid>
    {
        // فترات تنظيمية للدراسة
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public StudyType StudyType { get; set; }
        public PeriodType PeriodType { get; set; }
        public virtual ICollection<SystematicPeriod> SystematicPeriods { get; set; } = new HashSet<SystematicPeriod>();


    }
}
