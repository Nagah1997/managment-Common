using _4EPlatform.Application.Features.UserFeature.Command.Post;
using _4EPlatform.Domain.Models.User;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {
        public void UsersubstituteMapping()
        {
            CreateMap<InsertUsersubstituteRequest, Usersubstitute>();


        }
    }
}
