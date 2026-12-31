using _4EPlatform.Domain.Models.LookUp.SettingFilters;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterColumnSeed
{
    public static partial class SettingColumnsSeedData
    {
        #region أحكام غير مخرجة

        private static List<SettingFilterColumn> UnreleasedJudgmentSettingFilterColumnsData()
        {
            var filterId = Guid.Parse("5dc78f2e-3b58-4b8c-91ed-11a9df6adf8b");

            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("a1b2c3d4-1111-4aaa-8111-111111111111"),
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
                    Id = Guid.Parse("a1b2c3d4-2222-4aaa-8222-222222222222"),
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
                    Id = Guid.Parse("a1b2c3d4-3333-4aaa-8333-333333333333"),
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
                    Id = Guid.Parse("a1b2c3d4-4444-4aaa-8444-444444444444"),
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
                    Id = Guid.Parse("a1b2c3d4-5555-4aaa-8555-555555555555"),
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
                    Id = Guid.Parse("a1b2c3d4-6666-4aaa-8666-666666666666"),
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


        #region مسودة

        private static List<SettingFilterColumn> DraftSettingFilterColumnsData()
        {
            var filterId = Guid.Parse("7a5d5d89-ce36-4f06-8ff1-61f4670b190c");

            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("b1c2d3e4-1111-4aaa-8111-111111111111"),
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
                    Id = Guid.Parse("b1c2d3e4-2222-4aaa-8222-222222222222"),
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
                    Id = Guid.Parse("b1c2d3e4-3333-4aaa-8333-333333333333"),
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
                    Id = Guid.Parse("b1c2d3e4-4444-4aaa-8444-444444444444"),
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
                    Id = Guid.Parse("b1c2d3e4-5555-4aaa-8555-555555555555"),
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
                    Id = Guid.Parse("b1c2d3e4-6666-4aaa-8666-666666666666"),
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


        #region أحكام تم إخراجها

        private static List<SettingFilterColumn> ExtractedJudgmentSettingFilterColumnsData()
        {
            var filterId = Guid.Parse("576c4eda-df3c-40be-a3ad-e8cd7eaa34d5");

            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("c1d2e3f4-1111-4aaa-8111-111111111111"),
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
                    Id = Guid.Parse("c1d2e3f4-2222-4aaa-8222-222222222222"),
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
                    Id = Guid.Parse("c1d2e3f4-3333-4aaa-8333-333333333333"),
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
                    Id = Guid.Parse("c1d2e3f4-4444-4aaa-8444-444444444444"),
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
                    Id = Guid.Parse("c1d2e3f4-5555-4aaa-8555-555555555555"),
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
                    Id = Guid.Parse("c1d2e3f4-6666-4aaa-8666-666666666666"),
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