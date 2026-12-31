namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Put
{
    public class PutLK_ProjectCommand : IRequest<Result<PutLk_ProjectResponse>>
    {
        public PutLK_ProjectCommand(Guid id, PutLk_ProjectRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public PutLk_ProjectRequest dto { get; set; }
    }

}

