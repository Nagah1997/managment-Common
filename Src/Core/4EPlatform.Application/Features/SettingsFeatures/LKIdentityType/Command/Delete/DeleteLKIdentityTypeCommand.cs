namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Command.Delete
{
    public class DeleteLKIdentityTypeCommand : IRequest<Result<DeleteLKIdentityTypeResponse>>
    {
        public Guid Id { get; set; }
        public DeleteLKIdentityTypeCommand(Guid id)
        {
            Id = id;
        }
    }
}