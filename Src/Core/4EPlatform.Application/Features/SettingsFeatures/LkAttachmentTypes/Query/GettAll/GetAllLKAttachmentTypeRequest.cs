

namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Query.GettAll
{
    public class GetAllLKAttachmentTypeRequest
    {
        [PreventInjection]
        public string? Search {  get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
