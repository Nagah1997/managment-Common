namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Query.GetAll
{
    public class GetAllTransactionTypeDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
