

namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Put
{
    public class PutLk_ProjectRequest
    {
        [PreventInjection]
        public string TitleAr { get; set; }
        [PreventInjection]
        public string? DesciptionAr { get; set; }
        [PreventInjection]
        public string TitleEn { get; set; }
        [PreventInjection]
        public string? DesciptionEn { get; set; }
        public bool IsSeed { get; set; }
    }
}
