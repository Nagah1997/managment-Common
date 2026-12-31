namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Command.Put
{
    public class EditLK_TemplateCommand : IRequest<Result<EditLK_TemplateResponse>>
    {
        public EditLK_TemplateCommand(Guid id, EditLK_TemplateRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public EditLK_TemplateRequest dto { get; set; }
    }

}

