namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Query.GetAll
{
    public class GetAllLkTemplateDraftTypeResponse : ResponsePagination
    {
        public List<GetAllTemplateDraftTypeDto> dto { get; set; }
    }
}
