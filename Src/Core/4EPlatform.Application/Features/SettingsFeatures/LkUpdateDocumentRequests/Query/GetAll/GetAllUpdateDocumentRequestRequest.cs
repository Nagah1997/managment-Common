

namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Query.GetAll
{
    public class GetAllUpdateDocumentRequestRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        [PreventInjection]
        public string? Search { get; set; }
    }
}
