

namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Query.GetAll
{
    public class GetAllLKIdentityTypeRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        [PreventInjection]
        public string? SearchTerm { get; set; }
    }
}
