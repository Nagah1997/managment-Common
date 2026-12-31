

namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Command.Put
{
    public class UpdateLKIdentityTypeRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
    }
}