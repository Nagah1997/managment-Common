namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetAll
{
    public class GetLKTransactionLevelQuery : IRequest<Result<GetAllLkTransactionLevelResponse>>
    {
        public GetAllLKTransactionLevelRequest requestdto { get; set; }

        public GetLKTransactionLevelQuery(GetAllLKTransactionLevelRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }
}
