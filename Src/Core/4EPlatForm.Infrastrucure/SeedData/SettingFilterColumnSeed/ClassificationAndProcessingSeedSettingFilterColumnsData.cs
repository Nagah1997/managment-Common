using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterColumnSeed
{
    public static partial class SettingColumnsSeedData
    {
        #region أحكام غير معالجة
        private static List<SettingFilterColumn> GetClassificationAndProcessingInboxFilterColumns()
        {
            var filterId = Guid.Parse("5bf5c0e4-9d25-4eb1-b507-e527ab1192eb");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("74bbc2b9-e41e-44b2-9974-d9670b650a29"),
                    SettingFilterId = filterId,
                    Index = 1,
                    NameAr = "رقم الحكم",
                    NameEn = "Case Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("ed6bb9fb-da3a-42b2-a51b-0332bda81b9f"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "الدائرة",
                    NameEn = "Chamber",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("8e6df88a-fff9-4efa-9f2f-3173c6084715"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "التصنيف",
                    NameEn = "Classification",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("79713b0f-9011-43aa-b14e-86ec47bd6907"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "التاريخ",
                    NameEn = "Date",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("0cc861db-1ce4-45d2-aa27-7dcf2424865f"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "المسند إليه",
                    NameEn = "Referred to",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("f2aab170-39af-4057-97fb-d06de6a7ba75"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "حالة الاعتراض",
                    NameEn = "Status of objection",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
        #endregion
        #region المسودة
        private static List<SettingFilterColumn> GetClassificationAndProcessingInprogressFilterColumns()
        {
            var filterId = Guid.Parse("b3344932-5405-4490-b69d-de715798bdb6");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("5b6e14cd-a315-4517-a012-c3ea663206ac"),
                    SettingFilterId = filterId,
                    Index = 1,
                    NameAr = "رقم الحكم",
                    NameEn = "Case Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("be1e9302-17b3-489c-92ff-f672f2ad9115"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "الدائرة",
                    NameEn = "Chamber",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("9b561eeb-3b2e-4e0e-a68d-410bf5fc02b4"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "التصنيف",
                    NameEn = "Classification",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("b605f15e-889b-479a-a9d0-3571f6a5ac22"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "التاريخ",
                    NameEn = "Date",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("37ba076a-848c-440f-8917-160b9b8fe576"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "المسند إليه",
                    NameEn = "Referred to",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("f3611f9a-a2e3-4b0e-af5c-55b925981247"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "حالة الاعتراض",
                    NameEn = "Status of objection",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
        #endregion
        #region أحكام تم تصنيفها
        private static List<SettingFilterColumn> GetClassificationAndProcessingFinishedFilterColumns()
        {
            var filterId = Guid.Parse("076514dd-3107-4fc9-a698-9ad2f5619aec");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("c98bde75-ded9-4b75-8373-5b23512a0bbe"),
                    SettingFilterId = filterId,
                    Index = 1,
                    NameAr = "رقم الحكم",
                    NameEn = "Case Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("59bdaa94-c2f4-4a02-9da0-1ab4ab8e485b"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "الدائرة",
                    NameEn = "Chamber",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("ac809bca-db70-4c71-a7c8-4ff16cf2b15f"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "التصنيف",
                    NameEn = "Classification",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("0e59db07-1143-441b-94e9-715205a1fc3c"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "التاريخ",
                    NameEn = "Date",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("fe17d945-c49a-4e8b-aeb2-0033a998d49f"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "المسند إليه",
                    NameEn = "Referred to",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("61380ee3-41d8-44df-be66-dc059c6ef5b5"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "حالة الاعتراض",
                    NameEn = "Status of objection",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
        #endregion
    }
}