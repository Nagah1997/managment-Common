namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Query.GetById
{
    public class GetLKAttachmentByIdQuery : IRequest<Result<GetLKAttachmentTypeByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetLKAttachmentByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
