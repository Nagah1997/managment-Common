namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetById
{
    public class GetLKTransactionLevelByIdQuery : IRequest<Result<GetLKTransactionLevelByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetLKTransactionLevelByIdQuery(Guid id)
        {
            Id = id;
        }


    }
}
