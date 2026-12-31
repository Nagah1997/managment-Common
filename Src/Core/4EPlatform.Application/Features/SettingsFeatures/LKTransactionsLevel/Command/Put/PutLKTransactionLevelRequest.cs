

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Put
{
    public class PutLKTransactionLevelRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
        public float NumberOfHours { get; set; }
    }
}
