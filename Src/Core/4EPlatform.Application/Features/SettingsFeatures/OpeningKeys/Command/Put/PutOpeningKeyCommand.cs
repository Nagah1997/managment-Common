namespace _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Command.Put
{
    public class PutOpeningKeyCommand : IRequest<Result<PutOpeningKeyResponse>>
    {
        public PutOpeningKeyCommand(Guid id, PutOpeningKeyRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public PutOpeningKeyRequest dto { get; set; }
    }

}

