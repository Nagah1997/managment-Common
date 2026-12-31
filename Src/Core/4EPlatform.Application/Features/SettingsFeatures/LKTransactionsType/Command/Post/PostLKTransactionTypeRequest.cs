

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Post
{
    public class PostLKTransactionTypeRequest
    {
        [PreventInjection]
        public string NameAr { get; set; }
        [PreventInjection]
        public string NameEn { get; set; }
    }
}
