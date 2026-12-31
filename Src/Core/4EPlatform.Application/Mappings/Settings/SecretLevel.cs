using _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Put;
using _4EPlatform.Domain.Models.LookUp;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {


        public void SecretLevelMapping()
        {
            CreateMap<PostLK_SecretLevelRequest, LKSecretLevel>()
                .ForMember(d=>d.IsSeed , opt=> opt.MapFrom(x => false));

            CreateMap<PutLK_SecretLevelRequest, LKSecretLevel>();

        }
    }
}
