
namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Command.Create
{
    public class CreateLKIdentityTypeRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
    }
}