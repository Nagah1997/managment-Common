using Domain.Enums;
namespace _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Commands.Create

{
    public class CreateDefaultUserRequest
    {
        public Guid UserId { get; set; }
        public TeamMemberType TeamMemberType { get; set; }
        public DefaultUserType OrgType { get; set; }
    }
}

