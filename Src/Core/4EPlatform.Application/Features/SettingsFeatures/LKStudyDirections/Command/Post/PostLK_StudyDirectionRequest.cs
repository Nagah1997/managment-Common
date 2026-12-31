

namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Post
{
    public class PostLK_StudyDirectionRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
    }
}
