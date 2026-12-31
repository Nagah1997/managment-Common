using _4EPlatform.Domain.Models.LookUp.SettingFilters;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterSeed
{
    public static partial class SettingFilterSeedData
    {
        // ✅ تم توحيد الاسم ليصبح UserId
        private static readonly Guid userId = Guid.Parse("3eb17e81-ede8-4b02-90a1-3625e695af03");

        public static List<SettingFilter> GetSettingFilters()
        {
            var filters = new List<SettingFilter>();

            // جميع المراحل مفعل الآن
            filters.AddRange(GetCollectionAndSortingFilters());
            filters.AddRange(GetSelectionFilters());
            filters.AddRange(GetClassificationAndProcessingFilters());
            filters.AddRange(GetFinalReviewFilters());
            filters.AddRange(GetPublishingFilters());
            filters.AddRange(bondLibraryFilters());
            filters.AddRange(GetDirectingFilters());
            filters.AddRange(RequestSeedFilter());
            filters.AddRange(GetJudgmentsFilters());

            return filters;
        }
    }
}