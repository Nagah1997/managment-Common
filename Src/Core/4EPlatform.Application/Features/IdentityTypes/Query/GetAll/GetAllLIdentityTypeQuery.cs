using _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Query.GetAll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.IdentityTypes.Query.GetAll
{
    public class GetAllLIdentityTypeQuery : IRequest<Result<GetAllIdentityTypeResponse>>
    {
        public GetAllLIdentityTypeRequest requestdto { get; set; }

        public GetAllLIdentityTypeQuery(GetAllLIdentityTypeRequest Requestdto)
        {
            requestdto = Requestdto;
        }
    
    }
}
