using _4EPlatform.Domain.Models.LookUp.SettingFilters;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterColumnSeed
{
    public static partial class SettingColumnsSeedData
    {
        #region صندوق وارد
        private static List<SettingFilterColumn> RequestInboxSeedSettingFilterColumns()
        {
            var filterId = Guid.Parse("78c5567b-03b6-4c3b-929f-01ef4e4a1e9d");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("7c47e21f-e925-4634-89bf-43ee35fb40ca"),
                    SettingFilterId = filterId,
                    Index = 1,
                    NameAr = "رقم المعاملة",
                    NameEn = "Transction Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("3d282aa2-bebd-4788-9541-78f12928c721"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "مصدر الطلب",
                    NameEn = "Request Source",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },

                new SettingFilterColumn
                {
                    Id = Guid.Parse("77ae6072-1456-4514-98c3-5597e95fd01d"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "نوع الطلب",
                    NameEn = "Request Type",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("8a7c09a8-47ff-4329-b8fb-5b49b61e181c"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "مقدم الطلب",
                    NameEn = "Applicant",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("0b120931-70b2-4e35-be6a-98c4cb0dcbbc"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "تاريخ الطلب",
                    NameEn = "Request History",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
            };
        }
        #endregion
        #region طلبات قيد العمل
        private static List<SettingFilterColumn> RequestInProgressSeedSettingFilterColumns()
        {
            var filterId = Guid.Parse("8b24b0bb-12cf-4c33-a978-8abbfa623bd4");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("8d41b104-f4ec-4419-ae1f-9da31ee50eaf"),
                    SettingFilterId = filterId,
                    Index = 1,
                    NameAr = "رقم المعاملة",
                    NameEn = "Transction Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("5903d443-9071-40ef-93d2-0db24a22bdc1"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "مصدر الطلب",
                    NameEn = "Request Source",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },

                new SettingFilterColumn
                {
                    Id = Guid.Parse("ff78bfbd-3046-4e0b-966e-7ce9c3354ec1"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "نوع الطلب",
                    NameEn = "Request Type",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("0bc9f6ba-cb9a-4a42-bbec-9757327014c4"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "مقدم الطلب",
                    NameEn = "Applicant",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("6a853b46-a367-4c7f-8ae0-1a23492a98c3"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "تاريخ الطلب",
                    NameEn = "Request History",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
            };
        }
        #endregion
        #region طلبات سابقة
        private static List<SettingFilterColumn> ExRequestSeedSettingFilterColumns()
        {
            var filterId = Guid.Parse("6c39d80d-a3e7-420b-a80e-05018197b5f4");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("9b4b84ea-1133-451b-b0cb-3e5dc07990f2"),
                    SettingFilterId = filterId,
                    Index = 1,
                    NameAr = "رقم المعاملة",
                    NameEn = "Transction Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("fd567661-20dd-4ffe-b30e-9405bff5ba82"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "مصدر الطلب",
                    NameEn = "Request Source",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },

                new SettingFilterColumn
                {
                    Id = Guid.Parse("ae763a5d-7a72-49fa-abd0-b34902da0abc"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "نوع الطلب",
                    NameEn = "Request Type",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("0c235908-26dc-46eb-a8fa-ffda5f212ac4"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "مقدم الطلب",
                    NameEn = "Applicant",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("0637a217-2650-4a6c-8675-c074d4accce0"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "تاريخ الطلب",
                    NameEn = "Request History",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("d4c3f5d9-fe12-4f37-b55c-361b60e40491"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "حالة الطلب",
                    NameEn = "Request Status",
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