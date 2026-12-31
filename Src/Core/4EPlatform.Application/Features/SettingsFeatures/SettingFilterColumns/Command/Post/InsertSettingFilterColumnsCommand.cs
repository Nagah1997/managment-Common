namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Command.Post
{
    public class InsertSettingFilterColumnCommand : IRequest<Result<InsertSettingFilterColumnResponse>>
    {
        public InsertSettingFilterColumnRequest Dto { get; set; }

        public InsertSettingFilterColumnCommand(InsertSettingFilterColumnRequest dto)
        {
            Dto = dto;
        }


    }
}
