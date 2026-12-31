using _4EPlatform.Domain.Models.LookUp.SettingFilters;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterSeed
{
    public static partial class SettingFilterSeedData
    {
        private static List<SettingFilter> GetDirectingFilters()
        {
            return new List<SettingFilter>
            {
                new SettingFilter
                {
                    Id = Guid.Parse("5dc78f2e-3b58-4b8c-91ed-11a9df6adf8b"),
                    UserId = userId,
                    SettingName = "أحكام غير مخرجة",
                    IsActive = true,
                    OrgType = OrgType.Directing,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.UnreleasedJudgment,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("7a5d5d89-ce36-4f06-8ff1-61f4670b190c"),
                    UserId = userId,
                    SettingName = "مسودة",
                    IsActive = true,
                    OrgType = OrgType.Directing,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.draft,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("576c4eda-df3c-40be-a3ad-e8cd7eaa34d5"),
                    UserId = userId,
                    SettingName = "أحكام تم اخراجها",
                    IsActive = true,
                    OrgType = OrgType.Directing,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.extractedJudgment,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
            };
        }
    }
}