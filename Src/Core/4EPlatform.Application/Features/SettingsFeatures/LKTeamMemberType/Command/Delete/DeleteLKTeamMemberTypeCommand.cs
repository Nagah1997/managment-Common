namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Delete
{
    public class DeleteLKTeamMemberTypeCommand : IRequest<Result<DeleteLKTeamMemberTypeResponse>>
    {

        public Guid Id { get; set; }
        public DeleteLKTeamMemberTypeCommand(Guid id)
        {
            Id = id;
        }

    }
}
