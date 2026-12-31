namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Command.Put
{
    public class UpdateLKIdentityTypeCommand : IRequest<Result<UpdateLKIdentityTypeResponse>>
    {
        public UpdateLKIdentityTypeCommand(Guid id, UpdateLKIdentityTypeRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }
        public UpdateLKIdentityTypeRequest dto { get; set; }
    }
}