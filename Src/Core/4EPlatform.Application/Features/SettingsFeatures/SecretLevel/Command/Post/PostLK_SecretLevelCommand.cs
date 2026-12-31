namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Post
{
    public class PostLK_SecretLevelCommand : IRequest<Result<PostLK_SecretLevelResponse>>
    {
        public PostLK_SecretLevelRequest Dto { get; set; }

        public PostLK_SecretLevelCommand(PostLK_SecretLevelRequest dto)
        {
            Dto = dto;
        }

    }
}
