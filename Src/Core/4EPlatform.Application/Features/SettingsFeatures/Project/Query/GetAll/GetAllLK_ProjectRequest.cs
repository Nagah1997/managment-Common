

namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Query.GetAll
{
    public class GetAllLK_ProjectRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        [PreventInjection]
        public string? Search { get; set; }

    }
}
