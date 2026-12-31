using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterSeed
{
    public static partial class SettingFilterSeedData
    {
        private static List<SettingFilter> bondLibraryFilters()
        {
            return new List<SettingFilter>
            {
                new SettingFilter
                {
                    Id = Guid.Parse("3c9a8b7d-6e5f-4a1b-9c8d-7e6f5a4b3c2d"),
                    UserId = userId,
                    SettingName = "الصندوق الوارد",
                    IsActive = true,
                    OrgType = OrgType.bondLibrary,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Inbox,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("f8e7d6c5-b4a3-4928-8716-5a4b3c2d1e0f"),
                    UserId = userId,
                    SettingName = "أسانيد قيد المراجعة",
                    IsActive = true,
                    OrgType = OrgType.bondLibrary,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.InProgress,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d"),
                    UserId = userId,
                    SettingName = "كل الاسانيد المعتمدة",
                    IsActive = true,
                    OrgType = OrgType.bondLibrary,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Archived,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
    }
}