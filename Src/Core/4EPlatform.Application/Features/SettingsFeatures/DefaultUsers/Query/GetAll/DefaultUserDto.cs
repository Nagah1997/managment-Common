using System;

namespace _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Query.GetAll
{
    public class DefaultUserDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string UserfullName { get; set; }
        public string? UserImageUel { get; set; }
        public TeamMemberType TeamMemberType { get; set; }
        public int? MemberWeight { get; set; }
        public DefaultUserType OrgType { get; set; }
    }
}