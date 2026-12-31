namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Put
{
    public class PutLK_SecretLevelCommand : IRequest<Result<PutLK_SecretLevelResponse>>
    {
        public PutLK_SecretLevelCommand(Guid id, PutLK_SecretLevelRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public PutLK_SecretLevelRequest dto { get; set; }
    }


}

