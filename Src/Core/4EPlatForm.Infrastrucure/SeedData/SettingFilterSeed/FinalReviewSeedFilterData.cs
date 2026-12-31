using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterSeed
{
    public static partial class SettingFilterSeedData
    {
        private static List<SettingFilter> GetFinalReviewFilters()
        {
            try
            {
                return new List<SettingFilter>
            {
                new SettingFilter
                {
                    Id = Guid.Parse("d6efa197-bf94-46c5-bede-f491f149d479"),
                    UserId = userId,
                    SettingName = "أحكام غير معالجة",
                    IsActive = true,
                    OrgType = OrgType.FinalReview,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Inbox,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("5362474e-064d-4d10-beb3-879c3e6dd078"),
                    UserId = userId,
                    SettingName = "المسودة",
                    IsActive = true,
                    OrgType = OrgType.FinalReview,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.InProgress,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("08fee00f-c58b-4594-9429-2f67fd0e64b2"),
                    UserId = userId,
                    SettingName = "أحكام مستبعدة",
                    IsActive = true,
                    OrgType = OrgType.FinalReview,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.ExcludedRulings,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("0c143f16-f65a-4bb5-a74a-b5e693ed2ef5"),
                    UserId = userId,
                    SettingName = "أحكام تم تصنيفها",
                    IsActive = true,
                    OrgType = OrgType.FinalReview,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Archived,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
            }
            catch(Exception ex)
            {
                return new List<SettingFilter>();
                throw ex;
            }
        }
    }
}