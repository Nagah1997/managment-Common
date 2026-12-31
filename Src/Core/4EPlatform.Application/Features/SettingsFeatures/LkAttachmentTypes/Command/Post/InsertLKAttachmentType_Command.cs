namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Post
{
    public class InsertLKAttachmentType_Command : IRequest<Result<InsertLK_AttachmentTypeResponse>>
    {
        public InsertLK_AttachmentTypeRequest Dto { get; set; }

        public InsertLKAttachmentType_Command(InsertLK_AttachmentTypeRequest dto)
        {
            Dto = dto;
        }


    }
}
