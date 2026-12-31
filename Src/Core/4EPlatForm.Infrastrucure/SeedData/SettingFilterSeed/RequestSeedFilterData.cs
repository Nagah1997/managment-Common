using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterSeed
{
    public static partial class SettingFilterSeedData
    {
        private static List<SettingFilter> RequestSeedFilter()
        {
            return new List<SettingFilter>
            {
                new SettingFilter
                {
                    Id = Guid.Parse("78c5567b-03b6-4c3b-929f-01ef4e4a1e9d"),
                    UserId = userId,
                    SettingName = "صندوق الوارد",
                    IsActive = true,
                    OrgType = OrgType.Requests,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Inbox,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("8b24b0bb-12cf-4c33-a978-8abbfa623bd4"),
                    UserId = userId,
                    SettingName = "طلبات قيد العمل",
                    IsActive = true,
                    OrgType = OrgType.Requests,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.InProgress,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("6c39d80d-a3e7-420b-a80e-05018197b5f4"),
                    UserId = userId,
                    SettingName = "طلبات سابقة",
                    IsActive = true,
                    OrgType = OrgType.Requests,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Archived,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
    }
}