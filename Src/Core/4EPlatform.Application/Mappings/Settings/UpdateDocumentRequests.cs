using _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Command.Put;
using _4EPlatform.Domain.Models.LookUp;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {
        public void SLkUpdateDocumentRequestMapping()
        {
            CreateMap<PostLkUpdateDocumentRequestRequest, LkUpdateDocumentRequest>();
            CreateMap<PutLkUpdateDocumentRequestRequest, LkUpdateDocumentRequest>();

        }
    }
}


