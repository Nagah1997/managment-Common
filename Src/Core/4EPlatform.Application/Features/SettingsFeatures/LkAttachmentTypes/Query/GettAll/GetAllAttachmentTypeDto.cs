namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Query.GettAll
{
    public class GetAllAttachmentTypeDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string? NameEn { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
