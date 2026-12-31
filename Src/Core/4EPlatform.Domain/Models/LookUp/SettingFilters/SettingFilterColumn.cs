using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Domain.Models.LookUp.SettingFilters
{
    public class SettingFilterColumn : AuditEntity<Guid>
    {
        public Guid SettingFilterId { get; set; }
        public virtual SettingFilter SettingFilter { get; set; }
        public bool IsVisible { get; set; }
        public int Index { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }

    }
}
