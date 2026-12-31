namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Command.Delete
{
    public class DeleteLk_TemplateDraftTypeCommand : IRequest<Result<DeleteLK_TemplateDraftTypeResponse>>
    {

        public Guid Id { get; set; }
        public DeleteLk_TemplateDraftTypeCommand(Guid id)
        {
            Id = id;
        }

    }
}
