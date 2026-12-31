namespace _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Query.GetById
{
    public class GetOpeningKeyByIdQuery : IRequest<Result<GetOpeningKeyByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetOpeningKeyByIdQuery(Guid id)
        {
            Id = id;
        }

    }
}
