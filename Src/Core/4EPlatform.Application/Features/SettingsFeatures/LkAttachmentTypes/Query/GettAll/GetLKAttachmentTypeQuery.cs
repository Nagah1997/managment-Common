namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Query.GettAll
{
    public class GetLKAttachmentTypeQuery : IRequest<Result<GetAllLkAttachmentTypeResponse>>
    {
        public GetAllLKAttachmentTypeRequest requestdto { get; set; }

        public GetLKAttachmentTypeQuery(GetAllLKAttachmentTypeRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }
}
