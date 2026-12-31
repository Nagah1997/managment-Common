namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Post
{
    public class InsertSettingFilterCommand : IRequest<Result<InsertSettingFilterResponse>>
    {
        
        public InsertSettingFilterRequestDto Request { get; set; }

        public InsertSettingFilterCommand(InsertSettingFilterRequestDto requestDto)
        {
            Request = requestDto;
            
        }
    }
}
