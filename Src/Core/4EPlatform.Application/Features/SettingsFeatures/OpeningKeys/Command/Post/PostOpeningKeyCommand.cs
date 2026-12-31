namespace _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Command.Post
{
    public class PostOpeningKeyCommand : IRequest<Result<PostOpeningKeyResponse>>
    {
        public PostOpeningKeyRequest Dto { get; set; }

        public PostOpeningKeyCommand(PostOpeningKeyRequest dto)
        {
            Dto = dto;
        }

    }
}
