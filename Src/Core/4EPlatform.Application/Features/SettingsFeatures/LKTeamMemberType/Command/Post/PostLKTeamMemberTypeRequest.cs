

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Post
{
    public class PostLKTeamMemberTypeRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
    }
}
