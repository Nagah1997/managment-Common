using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterSeed
{
    public static partial class SettingFilterSeedData
    {
        private static List<SettingFilter> GetClassificationAndProcessingFilters()
        {
            return new List<SettingFilter>
            {
                new SettingFilter
                {
                    Id = Guid.Parse("5bf5c0e4-9d25-4eb1-b507-e527ab1192eb"),
                    UserId = userId,
                    SettingName = "أحكام غير معالجة",
                    IsActive = true,
                    OrgType = OrgType.ClassificationAndProcessing,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Inbox,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("b3344932-5405-4490-b69d-de715798bdb6"),
                    UserId = userId,
                    SettingName = "المسودة",
                    IsActive = true,
                    OrgType = OrgType.ClassificationAndProcessing,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.InProgress,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("076514dd-3107-4fc9-a698-9ad2f5619aec"),
                    UserId = userId,
                    SettingName = "أحكام تم تصنيفها",
                    IsActive = true,
                    OrgType = OrgType.ClassificationAndProcessing,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Archived,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
    }
}