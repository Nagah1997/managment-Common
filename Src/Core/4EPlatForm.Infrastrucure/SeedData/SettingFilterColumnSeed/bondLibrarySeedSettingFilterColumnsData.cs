using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterColumnSeed
{
    public static partial class SettingColumnsSeedData
    {
        #region الصندوق الوارد
        private static List<SettingFilterColumn> GetbondLibraryInboxFilterColumns()
        {
            var filterId = Guid.Parse("3c9a8b7d-6e5f-4a1b-9c8d-7e6f5a4b3c2d");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("d4e5f6a7-b8c9-4d1e-2f3a-4b5c6d7e8f9a"),
                    SettingFilterId = filterId,
                    Index = 1,
                    NameAr = "رقم السند",
                    NameEn = "Bond Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "نوع السند",
                    NameEn = "Bond Type",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("7f5f14b3-0a53-49c8-8c08-d1b2a1cc63df"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "نص السند",
                    NameEn = "Bond Description",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("2b3c4d5e-6f7a-48b9-c0d1-e2f3a4b5c6d7"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "مصدر السند",
                    NameEn = "Bond Source",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("c7d8e9f0-a1b2-43c4-d5e6-f7a8b9c0d1e2"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "التصنيف الشجري",
                    NameEn = "Tree Category",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("5a6b7c8d-9e0f-41a2-b3c4-d5e6f7a8b9c0"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "الكلمات المفتاحية",
                    NameEn = "Opening Key",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("e1f2a3b4-c5d6-47e8-f9a0-b1c2d3e4f5a6"),
                    SettingFilterId = filterId,
                    Index = 7,
                    NameAr = "تاريخ الإضافة",
                    NameEn = "Creation Date",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("7c8d9e0f-1a2b-43c4-d5e6-f7a8b9c0d1e2"),
                    SettingFilterId = filterId,
                    Index = 8,
                    NameAr = "المسئول",
                    NameEn = "Responsable User",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("4d5e6f7a-8b9c-40d1-e2f3-a4b5c6d7e8f9"),
                    SettingFilterId = filterId,
                    Index = 8,
                    NameAr = "الحالة",
                    NameEn = "Status",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
        #endregion

        #region أسانيد قيد المراجعة
        private static List<SettingFilterColumn> GetbondLibraryInprogressFilterColumns()
        {
            var filterId = Guid.Parse("f8e7d6c5-b4a3-4928-8716-5a4b3c2d1e0f");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("b9c0d1e2-f3a4-45b6-c7d8-e9f0a1b2c3d4"),
                    SettingFilterId = filterId,
                    Index = 1,
                    NameAr = "رقم السند",
                    NameEn = "Bond Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("0e1f2a3b-4c5d-46e7-f8a9-b0c1d2e3f4a5"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "نوع السند",
                    NameEn = "Bond Type",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("5e3917ee-174f-4ec1-ae0a-64e5f716d69a"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "نص السند",
                    NameEn = "Bond Description",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("8f9a0b1c-2d3e-44f5-a6b7-c8d9e0f1a2b3"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "مصدر السند",
                    NameEn = "Bond Source",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("6a7b8c9d-0e1f-42a3-b4c5-d6e7f8a9b0c1"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "التصنيف الشجري",
                    NameEn = "Tree Category",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("3b4c5d6e-7f8a-49b0-c1d2-e3f4a5b6c7d8"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "الكلمات المفتاحية",
                    NameEn = "Opening Key",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("d5e6f7a8-b9c0-41d2-e3f4-a5b6c7d8e9f0"),
                    SettingFilterId = filterId,
                    Index = 7,
                    NameAr = "تاريخ الإضافة",
                    NameEn = "Creation Date",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("2c3d4e5f-6a7b-48c9-d0e1-f2a3b4c5d6e7"),
                    SettingFilterId = filterId,
                    Index = 8,
                    NameAr = "المسئول",
                    NameEn = "Responsable User",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("f1a2b3c4-d5e6-47f8-a9b0-c1d2e3f4a5b6"),
                    SettingFilterId = filterId,
                    Index = 9,
                    NameAr = "الحالة",
                    NameEn = "Status",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
        #endregion

        #region كل الاسانيد المعتمدة
        private static List<SettingFilterColumn> GetbondLibraryFinishedFilterColumns()
        {
            var filterId = Guid.Parse("a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("9e0f1a2b-3c4d-45e6-f7a8-b9c0d1e2f3a4"),
                    SettingFilterId = filterId,
                    Index = 1,
                    NameAr = "رقم السند",
                    NameEn = "Bond Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("7d8e9f0a-1b2c-43d4-e5f6-a7b8c9d0e1f2"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "نوع السند",
                    NameEn = "Bond Type",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("f849df5d-4c9d-49e7-bf73-99a9b0968ec0"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "نص السند",
                    NameEn = "Bond Description",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("5c6d7e8f-9a0b-41c2-d3e4-f5a6b7c8d9e0"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "مصدر السند",
                    NameEn = "Bond Source",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("4b5c6d7e-8f9a-40b1-c2d3-e4f5a6b7c8d9"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "التصنيف الشجري",
                    NameEn = "Tree Category",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("3a4b5c6d-7e8f-49a0-b1c2-d3e4f5a6b7c8"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "الكلمات المفتاحية",
                    NameEn = "Opening Key",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("293a4b5c-6d7e-48f9-a0b1-c2d3e4f5a6b7"),
                    SettingFilterId = filterId,
                    Index = 7,
                    NameAr = "تاريخ الإضافة",
                    NameEn = "Creation Date",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("18293a4b-5c6d-47e8-f9a0-b1c2d3e4f5a6"),
                    SettingFilterId = filterId,
                    Index = 8,
                    NameAr = "المسئول",
                    NameEn = "Responsable User",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("0718293a-4b5c-46d7-e8f9-a0b1c2d3e4f5"),
                    SettingFilterId = filterId,
                    Index = 9,
                    NameAr = "الحالة",
                    NameEn = "Status",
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