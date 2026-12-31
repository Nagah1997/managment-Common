namespace _4EPlatform.Domain.Models.LookUp
{
    public class LKTransactionType : AuditEntity<Guid>
    {
        // طبيعة المعاملات
        public string NameAr { get; set; }
        public string NameEn { get; set; }


    }
}
