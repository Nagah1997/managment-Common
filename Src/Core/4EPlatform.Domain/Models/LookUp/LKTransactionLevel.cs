namespace _4EPlatform.Domain.Models.LookUp
{
    public class LKTransactionLevel : AuditEntity<Guid>
    {
        //درجات المعالجة[عادي-عاجل-عاجل جدا]
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public float NumberOfHours { get; set; }
        public bool IsSeed { get; set; }



    }
}
