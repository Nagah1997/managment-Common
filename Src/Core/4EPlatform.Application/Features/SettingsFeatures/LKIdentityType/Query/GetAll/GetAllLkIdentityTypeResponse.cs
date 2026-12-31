using System;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Query.GetAll
{
    public class GetAllLkIdentityTypeResponse : ResponsePagination
    {
        public List<GetAllLKIdentityTypeDto> dto { get; set; } = new List<GetAllLKIdentityTypeDto>();
        public DateTime? LastUpdated { get; set; }

    }
}
 