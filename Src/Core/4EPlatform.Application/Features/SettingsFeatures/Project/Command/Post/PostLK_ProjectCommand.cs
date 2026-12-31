namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Post
{
    public class PostLK_ProjectCommand : IRequest<Result<PostLK_ProjectResponse>>
    {
        public PostLK_ProjectRequest Dto { get; set; }

        public PostLK_ProjectCommand(PostLK_ProjectRequest dto)
        {
            Dto = dto;
        }

    }
}
