using _4EPlatform.Domain.Models.LookUp.SettingFilters;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterColumnSeed
{
    public static partial class SettingColumnsSeedData
    {
        private static readonly Guid UserId = Guid.Parse("3eb17e81-ede8-4b02-90a1-3625e695af03");

        /// <summary>
        /// Method رئيسي يجمع جميع أعمدة التصفية من جميع المراحل
        /// </summary>
        public static List<SettingFilterColumn> GetSettingFilterColumns()
        {
            var allColumns = new List<SettingFilterColumn>();

            // مرحلة الحصر والجمع
            allColumns.AddRange(GetCollectionAndSortingInboxFilterColumns());
            allColumns.AddRange(GetCollectionAndSortingInprogressFilterColumns());
            allColumns.AddRange(GetCollectionAndSortingFinishedFilterColumns());

            // مرحلة الإنتقاء (Selection)
            allColumns.AddRange(GetSelectionInboxFilterColumns());
            allColumns.AddRange(GetSelectionProposedRulingsFilterColumns());
            allColumns.AddRange(GetSelectionExcludedRulingsFilterColumns());
            allColumns.AddRange(GetSelectionReserveRulingsFilterColumns());
            allColumns.AddRange(GetSelectionSelectedRulingsFilterColumns());

            // مرحلة التصنيف والمعالجة (Classification & Processing)
            allColumns.AddRange(GetClassificationAndProcessingInboxFilterColumns());
            allColumns.AddRange(GetClassificationAndProcessingInprogressFilterColumns());
            allColumns.AddRange(GetClassificationAndProcessingFinishedFilterColumns());

            // مرحلة المراجعة النهائية (Final Review)
            allColumns.AddRange(GetFinalReviewInboxFilterColumns());
            allColumns.AddRange(GetFinalReviewInprogressFilterColumns());
            allColumns.AddRange(GetFinalReviewExcludedRulingsFilterColumns());
            allColumns.AddRange(GetFinalReviewFinishedFilterColumns());

            // مرحلة النشر (Publishing)
            allColumns.AddRange(GetPublishingInboxFilterColumns());
            allColumns.AddRange(GetPublishingInProgressFilterColumns());
            allColumns.AddRange(GetPublishingWithdrawnJudgementsFilterColumns());
            allColumns.AddRange(GetPublishedFinishedFilterColumns());

            // مرحلة الاخراج 
            allColumns.AddRange(UnreleasedJudgmentSettingFilterColumnsData());
            allColumns.AddRange(DraftSettingFilterColumnsData());
            allColumns.AddRange(ExtractedJudgmentSettingFilterColumnsData());


            // مكتبة الاسانيد
            allColumns.AddRange(GetbondLibraryInboxFilterColumns());
            allColumns.AddRange(GetbondLibraryInprogressFilterColumns());
            allColumns.AddRange(GetbondLibraryFinishedFilterColumns());


            // الطلبات
            allColumns.AddRange(RequestInboxSeedSettingFilterColumns());
            allColumns.AddRange(RequestInProgressSeedSettingFilterColumns());
            allColumns.AddRange(ExRequestSeedSettingFilterColumns());

            //الاحكام الواردة
            allColumns.AddRange(InboxCourtOfAppealRulingsSeedSettingFilterColumns());
            allColumns.AddRange(JudgmentsOfSupremeCourtSeedSettingFilterColumns());
            allColumns.AddRange(AuthorisedJudgmentsOfSupremeCourtSeedSettingFilterColumns());
            allColumns.AddRange(AuthorisedJudgmentsOfAppealCourtSeedSettingFilterColumns());
            allColumns.AddRange(DecisionsSeedSettingFilterColumns());
            allColumns.AddRange(AuthorisedJudgmentsSeedSettingFilterColumns());
            return allColumns;
        }
    }
}