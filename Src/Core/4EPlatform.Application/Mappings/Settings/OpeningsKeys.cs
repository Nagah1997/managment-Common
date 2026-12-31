using _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Command.Put;
using _4EPlatform.Domain.Models.LookUp;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {
        public void OpeningKeyMapping()
        {
            CreateMap<PostOpeningKeyRequest, OpeningKey>();
            CreateMap<PutOpeningKeyRequest, OpeningKey>();


        }
    }
}