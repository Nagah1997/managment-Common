

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Put
{
    public class PutLKTeamMemberTypeRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
    }
}
