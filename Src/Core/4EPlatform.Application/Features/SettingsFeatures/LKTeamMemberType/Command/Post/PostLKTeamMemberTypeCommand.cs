namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Post
{
    public class PostLKTeamMemberTypeCommand : IRequest<Result<PostLKTeamMemberTypeResponse>>
    {
        public PostLKTeamMemberTypeRequest Dto { get; set; }

        public PostLKTeamMemberTypeCommand(PostLKTeamMemberTypeRequest dto)
        {
            Dto = dto;
        }

    }
}
