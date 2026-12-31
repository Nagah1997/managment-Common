using _4EPlatform.Domain.Models.LookUp.SettingFilters;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterColumnSeed
{
    public static partial class SettingColumnsSeedData
    {
        #region الأحكام الغير منشورة
        private static List<SettingFilterColumn> GetPublishingInboxFilterColumns()
        {
            var filterId = Guid.Parse("1e26c7ab-8d93-4a83-8619-12fbb10c37ee");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("6574b49b-19a2-4ebe-83c7-79c43a1fb271"),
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
                    Id = Guid.Parse("f111df01-fbc8-4899-bdc4-386ec829eb5c"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "رقم المجلد",
                    NameEn = "Folder Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("9894a209-923d-4c42-967f-0fd8a314be9a"),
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
                    Id = Guid.Parse("2c8be8ad-01c3-4df1-884e-77bbc1130cc8"),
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
                    Id = Guid.Parse("97c647a9-66fa-4070-ab3d-e16f97f8e760"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "المسند إليه",
                    NameEn = "Assigned To",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },


            };
        }
        #endregion
        #region أحكام قيد السحب
        private static List<SettingFilterColumn> GetPublishingInProgressFilterColumns()
        {
            var filterId = Guid.Parse("6d3fd050-136b-4868-bb7c-fb206147d5ee");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("ae0494be-e0b0-4af5-8717-7e8535a4ccfc"),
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
                    Id = Guid.Parse("14c3da2d-c38f-4179-9fd4-46d104d08710"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "رقم المجلد",
                    NameEn = "Volume Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("14e0f8cd-ff42-4217-9b3e-5284e7746d8e"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "تاريخ النشر",
                    NameEn = "Date of publication",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("40659b20-a6f3-42bf-80b2-e1fa463a4d81"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "سبب السحب",
                    NameEn = "Reason for withdrawal",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("51965e0c-ad10-45eb-941f-ddf31a69a2e8"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "الدائرة",
                    NameEn = "Chamber",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("957fc2e8-e00b-4bba-a2b6-a9e16094e192"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "التصنيف",
                    NameEn = "Classification",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }      ,
                new SettingFilterColumn
                {
                    Id = Guid.Parse("b1613735-ed0a-4c8f-a312-4581c711a034"),
                    SettingFilterId = filterId,
                    Index = 7,
                    NameAr = "المسند اليه",
                    NameEn = "assign to",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
            };
        }
        #endregion
        #region أحكام مسحوبة
        private static List<SettingFilterColumn> GetPublishingWithdrawnJudgementsFilterColumns()
        {
            var filterId = Guid.Parse("59bfec14-2c5e-4a14-b4ec-5992a0a6a5ee");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("7ec1b364-17af-4201-af94-5ec74178b743"),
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
                    Id = Guid.Parse("a9291ab9-10fc-49e5-a01c-aaec0b6c56be"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "رقم المجلد",
                    NameEn = "Volume Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("184e6d38-1c1c-4658-b78f-c6a23a8a183e"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "تاريخ النشر",
                    NameEn = "Date of publication",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("97ca81a7-15db-42d6-9d51-7b8d8462d989"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "تاريخ السحب",
                    NameEn = "Withdrawal Date",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("f8c6c795-0649-45ea-89c1-774ceb87cbe7"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "سبب السحب",
                    NameEn = "Reason for withdrawal",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("8691e157-0abe-45d7-9ba9-de73036fe367"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "الدائرة",
                    NameEn = "Chamber",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("dc160f44-e12e-4f8e-8aa4-ba990a230fdb"),
                    SettingFilterId = filterId,
                    Index = 7,
                    NameAr = "التصنيف",
                    NameEn = "Classification",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                } ,
                new SettingFilterColumn
                {
                    Id = Guid.Parse("69f3176b-95b1-48a2-8186-09c090f4b8c2"),
                    SettingFilterId = filterId,
                    Index = 8,
                    NameAr = "المسند اليه",
                    NameEn = "assign to",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },

            };
        }
        #endregion
        #region أحكام تم نشرها
        private static List<SettingFilterColumn> GetPublishedFinishedFilterColumns()
        {
            var filterId = Guid.Parse("3e9e6a84-a035-4e88-91bc-b787afb315ee");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("4b1de13e-b492-468c-bc47-c8c7f9491574"),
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
                    Id = Guid.Parse("97961fa1-00d7-4564-8e41-fc19db70c74f"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "رقم المجلد",
                    NameEn = "Volume Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("97961fa1-00d7-4564-8e41-fc19db70c74e"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "تاريخ النشر",
                    NameEn = "Publish Date",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("b2656428-3559-44d0-adb6-4b2383abd3ba"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "الدائرة",
                    NameEn = "Chamber",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("60e85ce8-8acb-4de2-9026-fc7f14e53c04"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "التصنيف",
                    NameEn = "Classification",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("1e43b7a0-dda6-452b-ae32-0e2302648360"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "التاريخ",
                    NameEn = "Date",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }   ,
                new SettingFilterColumn
                {
                    Id = Guid.Parse("391ea869-323a-4a4b-ac94-5a7fc09069a5"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "المسند اليه",
                    NameEn = "assign to",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
            };
        }
        #endregion
    }
}