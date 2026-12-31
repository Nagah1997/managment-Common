namespace _4EPlatform.Domain.Models.LookUp.SettingFilters
{
    public class SettingFilter : AuditEntity<Guid>
    {
        public Guid UserId { get; set; }
        public string? SettingName { get; set; }
        public bool IsActive { get; set; }
        public OrgType OrgType { get; set; }
        public SettingFilterContext SettingFilterContext { get; set; }
        public bool IsSeed { get; set; }
        public virtual ICollection<SettingFilterColumn> Columns { get; set; } = new List<SettingFilterColumn>();

    }
}
