namespace _4EPlatform.Application.Features.UserFeature.GetAll
{
    public class GetAllUsersubstituteDto
    {
        public Guid Id { get; set; }
        public Guid substituteUserId { get; set; }
        public Guid MainUserId { get; set; }
        public substituteTeamMemberType substituteTeamMemberType { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
