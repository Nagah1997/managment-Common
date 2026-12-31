namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Query.GetById
{
    public class GetLK_SecretLevelByIdQuery : IRequest<Result<GetLK_SecretLevelByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetLK_SecretLevelByIdQuery(Guid id)
        {
            Id = id;
        }

    }
}
