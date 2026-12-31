namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Delete
{
    public class DeleteLk_ProjectCommand : IRequest<Result<DeleteLK_ProjectResponse>>
    {

        public Guid Id { get; set; }
        public DeleteLk_ProjectCommand(Guid id)
        {
            Id = id;
        }

    }
}
