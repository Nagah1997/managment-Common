namespace _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Query.GetAll
{
    public class GetAllOpeningKeyQuery : IRequest<Result<GetAllOpeningKeyResponse>>
    {
        public GetAllOpeningKeyRequest requestdto { get; set; }

        public GetAllOpeningKeyQuery(GetAllOpeningKeyRequest Requestdto)
        {
            requestdto = Requestdto;
        }


    }
}
