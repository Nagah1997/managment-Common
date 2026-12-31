using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using System;
using System.Collections.Generic;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterColumnSeed
{
    public static partial class SettingColumnsSeedData
    {
        #region أحكام غير معالجة
        private static List<SettingFilterColumn> GetFinalReviewInboxFilterColumns()
        {
            var filterId = Guid.Parse("d6efa197-bf94-46c5-bede-f491f149d479");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("f145b52e-5fc1-4e58-9820-4ef3810c945a"),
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
                    Id = Guid.Parse("2d1876ea-f996-4cdf-9efb-bda1bf4cf4d2"),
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
                    Id = Guid.Parse("4a6ee779-299e-420c-8320-e9fdc8a650b8"),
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
                    Id = Guid.Parse("5b75de23-87f8-4135-963a-d0b780f78418"),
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
                    Id = Guid.Parse("14a93a12-0d92-463b-9ce9-914bc3282f4e"),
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
                    Id = Guid.Parse("d5b510d3-5bf4-40da-aab1-1bc3a98c3beb"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "الإتاحية",
                    NameEn = "Availability",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
        #endregion
        #region المسودة
        private static List<SettingFilterColumn> GetFinalReviewInprogressFilterColumns()
        {
            var filterId = Guid.Parse("5362474e-064d-4d10-beb3-879c3e6dd078");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("e891dd92-bb0a-4802-919b-70c0a81e18c7"),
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
                    Id = Guid.Parse("08ae1c8e-62f7-4ed2-b479-4ad5a964a107"),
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
                    Id = Guid.Parse("ab7d3213-6a75-4214-9eb7-3a7d33433369"),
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
                    Id = Guid.Parse("055e4596-458b-42ba-8025-ffbfee9cae3e"),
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
                    Id = Guid.Parse("93678e0f-abf0-4575-abd6-79f54086beb2"),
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
                    Id = Guid.Parse("e5190681-658a-4431-98ec-57287b37c7db"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "الإتاحية",
                    NameEn = "Availability",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
        #endregion
        #region أحكام مستبعدة
        private static List<SettingFilterColumn> GetFinalReviewExcludedRulingsFilterColumns()
        {
            var filterId = Guid.Parse("08fee00f-c58b-4594-9429-2f67fd0e64b2");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("8345fd4d-d194-4be9-b77d-416ad0b8cb61"),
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
                    Id = Guid.Parse("3116f141-5fe4-4339-b1ad-cf59a3d3b197"),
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
                    Id = Guid.Parse("5b9afc8b-0e9e-4a22-a9f8-d41ab552aed2"),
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
                    Id = Guid.Parse("625a4570-ca3e-475e-a43f-f93469566738"),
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
                    Id = Guid.Parse("7bc1d04b-2096-4157-b646-92d841024f12"),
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
                    Id = Guid.Parse("b1ad4c77-f1c5-43f5-adae-15a9edb4e624"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "الإتاحية",
                    NameEn = "Availability",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
        #endregion
        #region أحكام تم مراجعتها
        private static List<SettingFilterColumn> GetFinalReviewFinishedFilterColumns()
        {
            var filterId = Guid.Parse("0c143f16-f65a-4bb5-a74a-b5e693ed2ef5");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("c36d9e4e-c39c-4762-86b9-1e0558801053"),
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
                    Id = Guid.Parse("c840408f-d9ca-4fc3-b530-367070c49cb6"),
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
                    Id = Guid.Parse("4d6c9705-0294-467b-b9be-cc25c7f9a7a8"),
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
                    Id = Guid.Parse("fe7a8bfe-b8cd-4e76-bdda-f16681a27257"),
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
                    Id = Guid.Parse("ae9eae2d-abe5-424e-8751-af8f9078aeee"),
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
                    Id = Guid.Parse("de52473d-a947-4896-bcd4-578b55ebc028"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "الإتاحية",
                    NameEn = "Availability",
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