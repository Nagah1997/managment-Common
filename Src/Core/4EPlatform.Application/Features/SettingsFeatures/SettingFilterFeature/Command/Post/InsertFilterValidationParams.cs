using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Post
{
    public class InsertFilterValidationParams
    {
        public IUnitOfWork UnitOfWork { get; set; }
        public IStringLocalizer<SharedResource> StringLocalizer { get; set; }
        public Guid UserId { get; set; }
        public string? FilterName { get; set; }
        public SettingFilterContext FilterContext { get; set; }
        public OrgType OrgType { get; set; }
    }
}
