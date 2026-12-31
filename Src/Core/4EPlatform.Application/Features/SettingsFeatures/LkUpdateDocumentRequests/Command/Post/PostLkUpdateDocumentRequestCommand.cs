namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Command.Post
{
    public class PostLkUpdateDocumentRequestCommand : IRequest<Result<PostLkUpdateDocumentRequestResponse>>
    {
        public PostLkUpdateDocumentRequestRequest Dto { get; set; }

        public PostLkUpdateDocumentRequestCommand(PostLkUpdateDocumentRequestRequest dto)
        {
            Dto = dto;
        }

    }
}
