namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.PutActive
{
    public class EditActiveSettingFilterCommand : IRequest<Result<EditActiveSettingFilterResponse>>
    {
        public Guid Id { get; set; }

        public EditActiveSettingFilterCommand( Guid id)
        {
            Id = id;
        }
    }
}
