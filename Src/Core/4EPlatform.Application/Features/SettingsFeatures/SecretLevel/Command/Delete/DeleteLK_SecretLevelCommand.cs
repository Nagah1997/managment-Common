namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Delete
{
    public class DeleteLK_SecretLevelCommand : IRequest<Result<DeleteLLK_SecretLevelResponse>>
    {

        public Guid Id { get; set; }
        public DeleteLK_SecretLevelCommand(Guid id)
        {
            Id = id;
        }

    }
}
