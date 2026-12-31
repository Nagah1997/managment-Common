

namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Query.GetById
{
    public class LkUpdateDocumentRequestDto
    {
        public Guid Id { get; set; }

        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
    }
}
