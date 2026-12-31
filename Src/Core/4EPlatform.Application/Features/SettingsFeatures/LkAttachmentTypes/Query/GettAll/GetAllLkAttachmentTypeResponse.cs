namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Query.GettAll
{
    public class GetAllLkAttachmentTypeResponse : ResponsePagination
    {
        public List<GetAllAttachmentTypeDto> dto { get; set; }
        public DateTime? LastUpdateDate { get; set; }
    }
}
