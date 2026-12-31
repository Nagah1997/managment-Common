

namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Query.GetAll
{
    public class GetAllUpdateDocumentRequestDto
    {

        public Guid Id { get; set; }

        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
