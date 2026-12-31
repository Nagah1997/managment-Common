namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Delete
{
    public class DeleteLK_StudyDirectionCommand : IRequest<Result<DeleteLK_StudyDirectionResponse>>
    {

        public Guid Id { get; set; }
        public DeleteLK_StudyDirectionCommand(Guid id)
        {
            Id = id;
        }

    }
}
