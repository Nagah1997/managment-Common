using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.EvenFeatures.Command.GetAll
{
    public class GetAllEvenQuery : IRequest<Result<GetAllEvenResponse>>
    {
        public GetAllEvenRequest Request { get; set; }
    }
}
