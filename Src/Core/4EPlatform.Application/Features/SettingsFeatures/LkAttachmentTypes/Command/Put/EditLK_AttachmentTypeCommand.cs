namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Put
{
    public class EditLK_AttachmentTypeCommand : IRequest<Result<EditLK_AttachmentTypeResponse>>
    {
        public EditLK_AttachmentTypeCommand(Guid id, EditLK_AttachmentTypeRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public EditLK_AttachmentTypeRequest dto { get; set; }

    }
}
