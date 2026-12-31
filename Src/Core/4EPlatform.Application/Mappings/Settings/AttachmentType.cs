using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Put;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {
        public void StudyAttachmentTypeMapping()
        {

            CreateMap<InsertLK_AttachmentTypeRequest, LkAttachmentType>();
            CreateMap<EditLK_AttachmentTypeRequest, LkAttachmentType>();



        }
    }
}