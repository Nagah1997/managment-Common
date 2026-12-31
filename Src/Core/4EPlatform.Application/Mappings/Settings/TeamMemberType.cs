using _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Put;
using _4EPlatform.Domain.Models.LookUp;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {
        public void TeamMemberTypeMapping()
        {
            CreateMap<PostLKTeamMemberTypeRequest, LKTeamMemberType>();
            CreateMap<PutLKTeamMemberTypeRequest, LKTeamMemberType>();

        }
    }
}
