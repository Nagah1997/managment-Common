using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterSeed
{
    public static partial class SettingFilterSeedData
    {
        private static List<SettingFilter> GetSelectionFilters()
        {
            return new List<SettingFilter>
            {
                new SettingFilter
                {
                    Id = Guid.Parse("95b5ce4e-744b-4962-98a1-7594a02a2dc3"),
                    UserId = userId,
                    SettingName = "أحكام غير معالجة",
                    IsActive = true,
                    OrgType = OrgType.Selection,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Inbox,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("26e340dc-5eba-4b71-b63f-beb71271fdb1"),
                    UserId = userId,
                    SettingName = "أحكام مقترحة الإنتقاء",
                    IsActive = true,
                    OrgType = OrgType.Selection,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.ProposedRulings,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("b9e2f39b-6e4a-4864-b2b3-cfe970a46d92"),
                    UserId = userId,
                    SettingName = "أحكام مستبعدة",
                    IsActive = true,
                    OrgType = OrgType.Selection,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.ExcludedRulings,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("bfdef55e-30f0-4f4e-8a56-705229a6cb27"),
                    UserId = userId,
                    SettingName = "أحكام أحتياطية",
                    IsActive = true,
                    OrgType = OrgType.Selection,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.ReserveRulings,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("474dc598-b0a9-461d-9adc-e16e1d565c18"),
                    UserId = userId,
                    SettingName = "أحكام منتقاه",
                    IsActive = true,
                    OrgType = OrgType.Selection,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.SelectedRulings,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
    }
}