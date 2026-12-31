using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Query.GetAll
{
   public class GetAllDefaultUserRequest
    {
        public TeamMemberType? TeamMemberType { get; set; }
        public DefaultUserType? OrgType { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
