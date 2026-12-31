

namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Post
{
    public class PostLK_ProjectRequest
    {

        [PreventInjection]
        public string TitleAr { get; set; }
        [PreventInjection]
        public string? DesciptionAr { get; set; }
        [PreventInjection]
        public string TitleEn { get; set; }
        [PreventInjection]
        public string? DesciptionEn { get; set; }

    }
}
