namespace _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Command.Delete
{
    public class DeleteOpeningKeyCommand : IRequest<Result<DeleteOpeningKeyResponse>>
    {

        public Guid Id { get; set; }
        public DeleteOpeningKeyCommand(Guid id)
        {
            Id = id;
        }

    }
}
