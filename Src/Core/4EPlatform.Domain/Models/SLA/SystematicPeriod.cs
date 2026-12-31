
namespace _4EPlatform.Domain.Models.SLA
{
    public class SystematicPeriod : AuditEntity<Guid>
    {
        // فترات النظامية للدراسة
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public SystematicType SystematicType { get; set; }
        public decimal Percentage { get; set; }
        public bool IsSeed { get; set; }
        public virtual RegularPeriod RegularPeriod { get; set; }
        public Guid RegularPeriodId { get; set; }
    }
}
