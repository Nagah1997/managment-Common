using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.ClanderFeatures
{
    public class GetClanderQuery :IRequest<Result<GetClanderResponse>>
    {
        public int Month { get; set; }

        public int Year { get; set; }

        public Guid UserId { get; set; }
    }
}
