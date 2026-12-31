using _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Put;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {
        public void StudyDirectionMapping()
        {
            CreateMap<PostLK_StudyDirectionRequest, LKStudyDirection>();
            CreateMap<PutLK_StudyDirectionRequest, LKStudyDirection>();

        }
    }
}
