namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Query.GetById
{
    public class GetLkUpdateDocumentRequestByIdQuery : IRequest<Result<GetLkUpdateDocumentRequestByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetLkUpdateDocumentRequestByIdQuery(Guid id)
        {
            Id = id;
        }

    }

}

