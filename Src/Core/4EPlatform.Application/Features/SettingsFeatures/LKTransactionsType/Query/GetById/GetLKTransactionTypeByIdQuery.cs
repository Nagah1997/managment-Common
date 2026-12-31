namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Query.GetById
{
    public class GetLKTransactionTypeByIdQuery : IRequest<Result<GetLKTransactionTypeByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetLKTransactionTypeByIdQuery(Guid id)
        {
            Id = id;
        }

    }
}
