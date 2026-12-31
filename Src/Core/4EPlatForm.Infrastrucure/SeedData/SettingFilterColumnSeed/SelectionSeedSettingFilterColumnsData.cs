using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterColumnSeed
{
    public static partial class SettingColumnsSeedData
    {
        #region أحكام غير معالجة
        private static List<SettingFilterColumn> GetSelectionInboxFilterColumns()
        {
            var filterId = Guid.Parse("95b5ce4e-744b-4962-98a1-7594a02a2dc3");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("eb9eb574-456f-48c0-85fd-6cf9117b3e30"),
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
                    Id = Guid.Parse("f97dcd85-377b-4b81-a24b-93e1b2a58d6a"),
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
                    Id = Guid.Parse("525caf6a-997b-413f-a162-9f0c4bb3158a"),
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
                    Id = Guid.Parse("da159522-7a17-4484-89f0-e8defe9ac142"),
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
                    Id = Guid.Parse("1ab214b8-1d4c-4abf-9744-fff40d0ef4b5"),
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
                    Id = Guid.Parse("b468a211-37dd-4018-8a79-c92d306a2dfd"),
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
        #region أحكام مقترحة الإنتقاء
        private static List<SettingFilterColumn> GetSelectionProposedRulingsFilterColumns()
        {
            var filterId = Guid.Parse("26e340dc-5eba-4b71-b63f-beb71271fdb1");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("5ceaa529-eae8-4e46-a220-e87b5853ab5b"),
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
                    Id = Guid.Parse("87e45d38-425e-4ad0-a00c-919cbfbbe290"),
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
                    Id = Guid.Parse("1583d45b-4959-4ad7-bf43-3d27b111f371"),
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
                    Id = Guid.Parse("5dd55314-ce73-4b06-926d-02004c7d8952"),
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
                    Id = Guid.Parse("5095a4ed-a1e4-4ec4-b857-a11ff68d1d6d"),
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
                    Id = Guid.Parse("5e0cb9ae-ac95-491a-88b7-1946dc21bcae"),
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
        #region أحكام مستبعدة
        private static List<SettingFilterColumn> GetSelectionExcludedRulingsFilterColumns()
        {
            var filterId = Guid.Parse("b9e2f39b-6e4a-4864-b2b3-cfe970a46d92");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("8f6c7db6-59e4-4c09-bdbc-da56daf44d69"),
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
                    Id = Guid.Parse("857e7912-5b17-4e99-a270-eae2360ce918"),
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
                    Id = Guid.Parse("2b1383f1-4809-4f6c-b42c-2a582f9a7c0f"),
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
                    Id = Guid.Parse("f6c7be34-6396-4d40-9afb-973a096f88ad"),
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
                    Id = Guid.Parse("9fdba83c-429c-4f53-968d-2f33fe046f0a"),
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
                    Id = Guid.Parse("12ac721e-ae9a-41a4-ad8d-f6e9a045aa30"),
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
        #region أحكام احتياطية
        private static List<SettingFilterColumn> GetSelectionReserveRulingsFilterColumns()
        {
            var filterId = Guid.Parse("bfdef55e-30f0-4f4e-8a56-705229a6cb27");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("de93b5e7-2603-4eef-82be-113ad59eb473"),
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
                    Id = Guid.Parse("1cbdd69b-0c48-41e1-9b91-ec9d20ee283d"),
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
                    Id = Guid.Parse("8515f020-2449-4d66-94ac-97244e4fcb81"),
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
                    Id = Guid.Parse("95ea24da-854b-482f-a029-4d621d3ea139"),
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
                    Id = Guid.Parse("866c7b19-d19d-4129-977b-0379c28adcff"),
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
                    Id = Guid.Parse("56c7962a-0a0f-4fce-8956-4cbba4ffc000"),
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
        #region أحكام منتقاه
        private static List<SettingFilterColumn> GetSelectionSelectedRulingsFilterColumns()
        {
            var filterId = Guid.Parse("474dc598-b0a9-461d-9adc-e16e1d565c18");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("d7b6d011-1a09-4261-9fde-299fbb9ef17a"),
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
                    Id = Guid.Parse("fd3c495a-b034-4e1b-a1ce-3ce0bb81f664"),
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
                    Id = Guid.Parse("6441026e-e60c-4475-abb3-25ab494eac70"),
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
                    Id = Guid.Parse("e36cc6c3-ffe8-4fad-a26c-38af022102dc"),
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
                    Id = Guid.Parse("5e4a70c6-9975-409c-9e90-90104023c50b"),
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
                    Id = Guid.Parse("9b45fdf4-5f95-4fa6-839f-1af1c00bca9a"),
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