using _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Command.Put;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {
        public void StudyDraftTemplateMapping()
        {

            CreateMap<InsertLK_TemplateDraftTypeRequest, TemplateDraftType>();
            CreateMap<EditLK_TemplateRequest, TemplateDraftType>();



        }
    }
}