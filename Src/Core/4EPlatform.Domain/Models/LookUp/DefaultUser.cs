namespace _4EPlatform.Domain.Models.LookUp
{
    public class DefaultUser : AuditEntity<Guid>
    {
        public Guid UserId { get; set; }
        public TeamMemberType TeamMemberType { get; set; }
        public int? MemberWeight { get; set; }
        public DefaultUserType OrgType { get; set; }
    }
}
