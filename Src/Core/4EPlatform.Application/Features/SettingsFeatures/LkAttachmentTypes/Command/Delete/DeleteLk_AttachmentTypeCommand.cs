namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Delete
{
    public class DeleteLk_AttachmentTypeCommand : IRequest<Result<DeleteLK_AttachmentTypeResponse>>
    {

        public Guid Id { get; set; }
        public DeleteLk_AttachmentTypeCommand(Guid id)
        {
            Id = id;
        }


    }
}
