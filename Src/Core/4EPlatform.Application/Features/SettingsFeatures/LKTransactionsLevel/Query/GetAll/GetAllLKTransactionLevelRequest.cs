

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetAll
{

    public class GetAllLKTransactionLevelRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        [PreventInjection]
        public string? Search {  get; set; }
    }
}
