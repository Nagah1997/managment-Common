using _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Put;
using _4EPlatform.Domain.Models.LookUp;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {
        public void ProjectMapping()
        {
            CreateMap<PostLK_ProjectRequest, LKProject>();
            CreateMap<PutLk_ProjectRequest, LKProject>();


        }
    }
}
