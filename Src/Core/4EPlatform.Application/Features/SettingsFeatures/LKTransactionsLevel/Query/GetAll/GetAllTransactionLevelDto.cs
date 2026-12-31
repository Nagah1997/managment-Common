namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetAll
{
    public class GetAllTransactionLevelDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public float NumberOfHours { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
