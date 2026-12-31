
using _4EPlatform.Application.Features.VacationsFeatures.Query.GetAll;

namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetByUserId
{
    public class UserDetails : UserInfo
    {
      
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? Address { get; set; }
        public string ImageUrl { get; internal set; }
    }

}
