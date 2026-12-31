

namespace _4EPlatform.Domain.Models.LookUp
{
    public class LKProject : AuditEntity<Guid>
    {
        public string TitleAr { get; set; }
        public string? DesciptionAr { get; set; }
        public string TitleEn { get; set; }
        public string? DesciptionEn { get; set; }
        public bool IsSeed { get; set; }


    }
}
