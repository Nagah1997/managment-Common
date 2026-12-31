namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Put
{
    public class PutLLKTeamMemberTypeCommand : IRequest<Result<PutLKTeamMemberTypeResponse>>
    {
        public Guid Id { get; set; }
        public PutLKTeamMemberTypeRequest dto { get; set; }
        public PutLLKTeamMemberTypeCommand(Guid id, PutLKTeamMemberTypeRequest dto)
        {
            Id = id;
            this.dto = dto;
        }




    }
}

