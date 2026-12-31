namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Put
{
    public class EditSettingFilterCommand : IRequest<Result<EditSettingFilterResponse>>
    {
        public Guid Id { get; set; }
        public EditSettingFilterRequestDto Request { get; set; }

        public EditSettingFilterCommand(EditSettingFilterRequestDto requestDto, Guid id)
        {
            Request = requestDto;
            Id = id;
        }
    }
}
