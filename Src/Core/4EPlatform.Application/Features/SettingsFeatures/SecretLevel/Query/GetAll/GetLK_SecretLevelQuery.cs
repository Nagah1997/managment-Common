namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Query.GetAll
{
    public class GetLK_SecretLevelQuery : IRequest<Result<GetAllLkSecretLevelResponse>>
    {
        public GetAllLK_SecretLevelRequest requestdto { get; set; }

        public GetLK_SecretLevelQuery(GetAllLK_SecretLevelRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }
}
