
namespace _4EPlatform.Domain.Models.User
{
    public class Usersubstitute : AuditEntity<Guid>
    {
        public Guid substituteUserId { get; set; }
        public Guid MainUserId { get; set; }
        public substituteTeamMemberType substituteTeamMemberType { get; set; }

    }
}
