

namespace _4EPlatform.Domain.Models.LookUp
{
    public class LKTeamMemberType : AuditEntity<Guid>
    {
        // دارس - مشارك-معتمد)نوع فريق العمل
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }


    }
}
