using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.IdentityTypes.Query.GetAll
{
    public class GetAllIdentityTypeDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
