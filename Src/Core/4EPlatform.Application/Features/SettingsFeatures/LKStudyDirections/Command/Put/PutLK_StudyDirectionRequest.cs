

namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Put
{
    public class PutLK_StudyDirectionRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
    }
}

