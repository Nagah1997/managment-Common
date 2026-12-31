

namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Post
{
    public class InsertLK_AttachmentTypeRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string? NameEn { get; set; }

    }
}
