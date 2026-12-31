

namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Query.GetAll
{
    public class GetAllLK_SecretLevelRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        [PreventInjection]
        public string? Search {  get; set; }
    }
}
