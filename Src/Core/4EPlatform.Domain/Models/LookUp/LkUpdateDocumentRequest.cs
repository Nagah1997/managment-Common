
namespace _4EPlatform.Domain.Models.LookUp
{
    public class LkUpdateDocumentRequest : AuditEntity<Guid>
    {
        [PreventInjection]
        public string NameEn { get; set; }
        [PreventInjection]
        public string NameAr { get; set; }
        public bool FromSeed { get; set; }


    }
}
