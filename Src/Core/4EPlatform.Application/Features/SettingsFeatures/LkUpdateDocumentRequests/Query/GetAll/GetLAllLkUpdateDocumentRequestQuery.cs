namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Query.GetAll
{
    public class GetLAllLkUpdateDocumentRequestQuery : IRequest<Result<GetAllUpdateDocumentRequestResponse>>
    {
        public GetAllUpdateDocumentRequestRequest requestdto { get; set; }

        public GetLAllLkUpdateDocumentRequestQuery(GetAllUpdateDocumentRequestRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }
}
