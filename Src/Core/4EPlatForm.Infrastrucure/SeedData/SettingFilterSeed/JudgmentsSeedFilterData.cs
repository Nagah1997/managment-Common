using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterSeed
{
    public static partial class SettingFilterSeedData
    {
        private static List<SettingFilter> GetJudgmentsFilters()
        {
            return new List<SettingFilter>
            {
                new SettingFilter
                {
                    Id = Guid.Parse("5882ad67-976a-41ea-8c8a-b2a6524b01ef"),
                    UserId = userId,
                    SettingName = "الأحكام الواردة لأحكام محكمة الاستئناف",
                    IsActive = true,
                    OrgType = OrgType.Judgments,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.InboxCourtOfAppealRulings,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("133f05f9-4909-4ded-8d93-b1d5edf2568d"),
                    UserId = userId,
                    SettingName = "الأحكام الواردة لأحكام المحكمة العليا",
                    IsActive = true,
                    OrgType = OrgType.Judgments,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.JudgmentsOfSupremeCourt,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("ed28acdb-167e-4cb7-9daf-96e5171d39ba"),
                    UserId = userId,
                    SettingName = "أحكام معتمدة الإستخدام لأحكام المحكمة العليا",
                    IsActive = true,
                    OrgType = OrgType.Judgments,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.AuthorisedJudgmentsOfSupremeCourt,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("16179e7c-8d73-48ba-b300-4ea8a7a57859"),
                    UserId = userId,
                    SettingName = "أحكام معتمدة الإستخدام لأحكام المحكمة الاستئناف",
                    IsActive = true,
                    OrgType = OrgType.Judgments,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.AuthorisedJudgmentsOfAppealCourt,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("2c8e4c22-b8c3-40b3-8c7b-e683ac374b36"),
                    UserId = userId,
                    SettingName = "القرارات",
                    IsActive = true,
                    OrgType = OrgType.Judgments,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.Decisions,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilter
                {
                    Id = Guid.Parse("42c93474-feb8-477b-8263-ad988ed23d40"),
                    UserId = userId,
                    SettingName = "قرارات معتمدة الإستخدام",
                    IsActive = true,
                    OrgType = OrgType.Judgments,
                    IsSeed = true,
                    SettingFilterContext = SettingFilterContext.AuthorisedJudgments,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
            };
        }
    }
}