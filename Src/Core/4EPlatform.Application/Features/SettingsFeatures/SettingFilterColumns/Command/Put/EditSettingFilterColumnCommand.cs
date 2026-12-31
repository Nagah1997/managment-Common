namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Command.Put
{
    public class EditSettingFilterColumnCommand : IRequest<Result<EditSettingFilterColumnResponse>>
    {
        public EditSettingFilterColumnCommand(Guid id, EditSettingFilterColumnRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public EditSettingFilterColumnRequest dto { get; set; }

    }
}
