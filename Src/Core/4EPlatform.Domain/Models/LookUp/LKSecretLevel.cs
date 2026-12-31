namespace _4EPlatform.Domain.Models.LookUp
{
    public class LKSecretLevel : AuditEntity<Guid>
    {
        //درجات السرية
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public int Weight { get; set; }
        public string Color { get; set; }
        public bool IsScureAttachment { get; set; } = false;



    }
}
