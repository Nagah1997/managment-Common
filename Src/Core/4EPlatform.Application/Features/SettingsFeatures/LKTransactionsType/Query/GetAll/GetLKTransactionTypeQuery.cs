namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Query.GetAll
{
    public class GetLKTransactionTypeQuery : IRequest<Result<GetAllLkTransactionTypeResponse>>
    {

        public GetAllLKTransactionTypeRequest requestdto { get; set; }

        public GetLKTransactionTypeQuery(GetAllLKTransactionTypeRequest Requestdto)
        {
            requestdto = Requestdto;
        }
    }
}
