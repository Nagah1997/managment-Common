namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Command.Delete
{
    public class DeleteLkUpdateDocumentRequestCommand : IRequest<Result<DeleteLkUpdateDocumentRequestResponse>>
    {

        public Guid Id { get; set; }
        public DeleteLkUpdateDocumentRequestCommand(Guid id)
        {
            Id = id;
        }

    }
}
