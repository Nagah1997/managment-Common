namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Command.Put
{
    public class PutLkUpdateDocumentRequestCommand : IRequest<Result<PutLkUpdateDocumentRequestResponse>>
    {
        public PutLkUpdateDocumentRequestCommand(Guid id, PutLkUpdateDocumentRequestRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public PutLkUpdateDocumentRequestRequest dto { get; set; }
    }

}

