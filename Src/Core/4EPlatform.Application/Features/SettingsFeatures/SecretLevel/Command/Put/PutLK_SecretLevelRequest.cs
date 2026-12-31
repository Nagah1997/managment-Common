
namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Put
{
    public class PutLK_SecretLevelRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
        [PreventInjection]
        public string Color { get; set; }
        public int Weight { get; set; }
    }
}
