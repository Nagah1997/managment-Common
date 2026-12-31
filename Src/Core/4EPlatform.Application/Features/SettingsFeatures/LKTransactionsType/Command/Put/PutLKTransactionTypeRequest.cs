

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Put
{
    public class PutLKTransactionTypeRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
    }
}
