using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterSeed
{
    public static partial class SettingFilterSeedData
    {
        private static List<SettingFilter> GetPublishingFilters()
        {
            return new List<SettingFilter>
            {
                new SettingFilter
                {
                    Id = Guid.Parse("1e26c7ab-8d93-4a83-8619-12fbb10c37ee"),
                    UserId = userId,
                    SettingName = "الأحكام الغير منشورة",
                    IsActive = true,
                    OrgType = OrgType.Publishing,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.UnPublished,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("6d3fd050-136b-4868-bb7c-fb206147d5ee"),
                    UserId = userId,
                    SettingName = "أحكام قيد السحب",
                    IsActive = true,
                    OrgType = OrgType.Publishing,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.InprogressWithdrawal,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("59bfec14-2c5e-4a14-b4ec-5992a0a6a5ee"),
                    UserId = userId,
                    SettingName = "أحكام مسحوبة",
                    IsActive = true,
                    OrgType = OrgType.Publishing,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.WithdrawnJudgements,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("3e9e6a84-a035-4e88-91bc-b787afb315ee"),
                    UserId = userId,
                    SettingName = "أحكام تم نشرها",
                    IsActive = true,
                    OrgType = OrgType.Publishing,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Published,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
    }
}