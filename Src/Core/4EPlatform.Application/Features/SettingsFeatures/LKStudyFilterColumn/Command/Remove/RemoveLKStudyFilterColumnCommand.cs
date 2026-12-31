namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Remove
{
    public class RemoveLKStudyFilterColumnCommand : IRequest<Result<RemoveLKStudyFilterColumnResponse>>
    {
        public RemoveLKStudyFilterColumnCommand(Guid id)
        {
            Id = id;
        }
        public Guid Id { get; set; }
    }
}
