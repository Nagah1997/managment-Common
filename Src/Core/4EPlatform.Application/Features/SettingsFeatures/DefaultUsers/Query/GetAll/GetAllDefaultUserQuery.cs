using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Query.GetAll
{
    public class GetAllDefaultUserQuery : IRequest<Result<GetAllDefaultUserResponse>>

    {
        public GetAllDefaultUserRequest Request { get; set; }
    }
}
