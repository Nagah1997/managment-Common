using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterSeed
{
    public static partial class SettingFilterSeedData
    {
        private static List<SettingFilter> GetCollectionAndSortingFilters()
        {
            return new List<SettingFilter>
            {
                new SettingFilter
                {
                    Id = Guid.Parse("031c8413-7a73-4028-aac2-c466e825773c"),
                    UserId = userId,
                    SettingName = "أحكام غير معالجة",
                    IsActive = true,
                    OrgType = OrgType.CollectionAndSorting,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Inbox,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("8d35eefe-822f-4745-93b3-f6edc190a8a3"),
                    UserId = userId,
                    SettingName = "أحكام منظورة",
                    IsActive = true,
                    OrgType = OrgType.CollectionAndSorting,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.InProgress,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("3b4ecc2d-e2c7-430b-bc38-e8712adabebe"),
                    UserId = userId,
                    SettingName = "أحكام مفروزة",
                    IsActive = true,
                    OrgType = OrgType.CollectionAndSorting,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Archived,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
    }
}