namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Command.Post
{
    public class InsertLKTemplateDraftType_Command : IRequest<Result<InsertLK_TemplateDraftTypeResponse>>
    {
        public InsertLK_TemplateDraftTypeRequest Dto { get; set; }

        public InsertLKTemplateDraftType_Command(InsertLK_TemplateDraftTypeRequest dto)
        {
            Dto = dto;
        }

    }
}
