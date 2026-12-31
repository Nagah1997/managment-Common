namespace _4EPlatform.Application.Features.UserFeature.Command.Post
{
    public class InsertUsersubstituteRequest
    {
        public Guid substituteUserId { get; set; }
        public Guid MainUserId { get; set; }
        public substituteTeamMemberType substituteTeamMemberType { get; set; }
    }
}
