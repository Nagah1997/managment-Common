namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetById
{
    public class LKTransactionLevelDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public float NumberOfHours { get; set; }
    }
}
