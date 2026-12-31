using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterColumnSeed
{
    public static partial class SettingColumnsSeedData
    {
        #region أحكام غير معالجة
        private static List<SettingFilterColumn> GetCollectionAndSortingInboxFilterColumns()
        {
            var filterId = Guid.Parse("031c8413-7a73-4028-aac2-c466e825773c");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("5c51418f-dbb9-4107-8b48-20bbeee5a60c"),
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
                    Id = Guid.Parse("66c3cc04-13dc-49dc-858d-eaee4927163f"),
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
                    Id = Guid.Parse("aebaf30a-9922-4bab-8011-ae913a5d5c4d"),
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
                    Id = Guid.Parse("eb4ad54b-728f-4b68-ad61-9d31cfea4da8"),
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
                    Id = Guid.Parse("35bf6ba5-3d8d-4b9c-81db-a9471006f449"),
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
                    Id = Guid.Parse("e325288a-f7ec-4f0c-ab53-03b1aa771172"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "حالة الاعتراض",
                    NameEn = "Status of objection",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("8fd2f38c-6b8c-4ddb-a677-b6647957360b"),
                    SettingFilterId = filterId,
                    Index = 7,
                    NameAr = "سبب إقتراح الفرز",
                    NameEn = "Reason for proposing a recount",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
        #endregion
        #region أحكام منظورة
        private static List<SettingFilterColumn> GetCollectionAndSortingInprogressFilterColumns()
        {
            var filterId = Guid.Parse("8d35eefe-822f-4745-93b3-f6edc190a8a3");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("e861a0a8-d9eb-4889-ae4d-9ac5edb40a06"),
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
                    Id = Guid.Parse("705fe3c7-7df1-448a-83cb-52ff670eadc6"),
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
                    Id = Guid.Parse("aeb7b1a1-c27c-40ca-8893-7809451cc89d"),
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
                    Id = Guid.Parse("124e23e2-8586-4200-906e-cc23b4b0e268"),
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
                    Id = Guid.Parse("a96c9018-cae3-45cb-bc09-7fc0f902a5f5"),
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
                    Id = Guid.Parse("18f8cacc-66bb-4e72-8dde-74f91956d67a"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "حالة الاعتراض",
                    NameEn = "Status of objection",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("ecbec664-a51b-4cf8-9718-6662e9f702f1"),
                    SettingFilterId = filterId,
                    Index = 7,
                    NameAr = "سبب إقتراح الفرز",
                    NameEn = "Reason for proposing a recount",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
        #endregion
        #region أحكام مفروزة
        private static List<SettingFilterColumn> GetCollectionAndSortingFinishedFilterColumns()
        {
            var filterId = Guid.Parse("3b4ecc2d-e2c7-430b-bc38-e8712adabebe");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("58bea847-1392-4a76-a696-447341747192"),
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
                    Id = Guid.Parse("7aab4f35-4a91-4a92-8a19-8bb39cf7065b"),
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
                    Id = Guid.Parse("2b618f3f-df5b-40cb-bd73-7cb341a3c328"),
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
                    Id = Guid.Parse("4d3c14f9-5883-4e45-8bd3-094dc52e4275"),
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
                    Id = Guid.Parse("583bd4f6-2c66-452b-858c-c6ed484db5ed"),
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
                    Id = Guid.Parse("8f8341ed-0402-4776-9735-023209da35ac"),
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