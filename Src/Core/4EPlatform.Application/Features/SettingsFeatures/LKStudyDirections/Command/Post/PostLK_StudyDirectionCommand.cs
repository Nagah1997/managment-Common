namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Post
{
    public class PostLK_StudyDirectionCommand : IRequest<Result<PostLK_StudyDirectionResponse>>
    {
        public PostLK_StudyDirectionRequest Dto { get; set; }

        public PostLK_StudyDirectionCommand(PostLK_StudyDirectionRequest dto)
        {
            Dto = dto;
        }

    }
}
