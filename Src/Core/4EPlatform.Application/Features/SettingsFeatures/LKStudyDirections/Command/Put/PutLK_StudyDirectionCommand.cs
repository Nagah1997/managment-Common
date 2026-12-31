namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Put
{
    public class PutLK_StudyDirectionCommand : IRequest<Result<PutLK_StudyDirectionResponse>>
    {
        public PutLK_StudyDirectionCommand(Guid id, PutLK_StudyDirectionRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public PutLK_StudyDirectionRequest dto { get; set; }
    }

}

