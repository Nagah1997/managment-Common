using _4EPlatform.Domain.Models.LookUp.SettingFilters;

namespace _4EPlatform.Infrastructure.SeedData.SettingFilterColumnSeed
{
    public static partial class SettingColumnsSeedData
    {
        #region الأحكام الواردة لأحكام محكمة الاستئناف
        private static List<SettingFilterColumn> InboxCourtOfAppealRulingsSeedSettingFilterColumns()
        {
            var filterId = Guid.Parse("5882ad67-976a-41ea-8c8a-b2a6524b01ef");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("5ddd3786-b06d-4253-b9e7-6d2afe1e6a2c"),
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
                    Id = Guid.Parse("e8273901-0e3b-41e6-9c7c-d08e3491ea88"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "محكمة الاستئناف",
                    NameEn = "Court of Appeal",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("5b9401fd-da0a-4647-9d9f-eeb236bb6f5b"),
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
                    Id = Guid.Parse("22613fd8-63f0-4689-a0eb-da4727cb50ab"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "رقم الدعوى بالمحكمة الإدارية",
                    NameEn = "Administrative Court case number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("a0a7a2bf-42b1-4890-b041-263e31228f0b"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "رقم الدعوى بمحكمة الاستئناف",
                    NameEn = "Case number at the Court of Appeal",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("45779a1c-d184-486f-9271-95ad23b13547"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "رقم الاعتراض بالمحكمة العليا",
                    NameEn = "Supreme Court case number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("d562a4f6-436a-44c3-8e1d-199697c79e45"),
                    SettingFilterId = filterId,
                    Index = 7,
                    NameAr = "التاريخ",
                    NameEn = "Date",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },



            };
        }
        #endregion

        #region الأحكام الواردة لأحكام المحكمة العليا
        private static List<SettingFilterColumn> JudgmentsOfSupremeCourtSeedSettingFilterColumns()
        {
            var filterId = Guid.Parse("133f05f9-4909-4ded-8d93-b1d5edf2568d");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("d3272e26-d551-46f7-b943-6fb6353a113c"),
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
                    Id = Guid.Parse("09208b7e-6ac3-4262-947c-f86f6427757a"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "المحكمة العليا",
                    NameEn = "Supreme Court",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("76d06f67-08c8-4533-b51d-fdacfbb356cb"),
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
                    Id = Guid.Parse("c4151740-7d73-418d-a45b-e34d40edeb07"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "رقم الدعوى بالمحكمة الإدارية",
                    NameEn = "Administrative Court case number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("5c8829f1-8859-407c-bd5b-6c03aa2ac754"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "رقم الدعوى بمحكمة الاستئناف",
                    NameEn = "Case number at the Court of Appeal",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("46cc48a7-7832-4557-b253-b26e1242b425"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "رقم الاعتراض بالمحكمة العليا",
                    NameEn = "Supreme Court case number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },

            };
        }
        #endregion

        #region أحكام معتمدة الإستخدام لأحكام المحكمة العليا


        private static List<SettingFilterColumn> AuthorisedJudgmentsOfSupremeCourtSeedSettingFilterColumns()
        {
            var filterId = Guid.Parse("ed28acdb-167e-4cb7-9daf-96e5171d39ba");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("17f223fa-359b-400a-95cf-d4dcf2db2787"),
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
                    Id = Guid.Parse("f4b86f96-8548-4391-824d-8f142fde7f37"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "محكمة الاستئناف",
                    NameEn = "Court of Appeal",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("ed2a776b-7109-43d0-8008-e945b3c0bb38"),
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
                    Id = Guid.Parse("75620276-5179-4a6d-8efd-a87b4748d4de"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "رقم الدعوى بالمحكمة الإدارية",
                    NameEn = "Administrative Court case number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("4e1ee8ab-8324-4e84-9369-2fca790c2af4"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "رقم الدعوى بمحكمة الاستئناف",
                    NameEn = "Case number at the Court of Appeal",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("7ccb4596-9bfd-429d-9a2f-6569cdef4050"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "رقم الاعتراض بالمحكمة العليا",
                    NameEn = "Supreme Court case number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("7292835c-ca83-4140-aca8-135e87e118ed"),
                    SettingFilterId = filterId,
                    Index = 7,
                    NameAr = "التاريخ",
                    NameEn = "Date",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },



            };
        }
        #endregion

        #region أحكام معتمدة الإستخدام لأحكام المحكمة الاستئناف

        private static List<SettingFilterColumn> AuthorisedJudgmentsOfAppealCourtSeedSettingFilterColumns()
        {
            var filterId = Guid.Parse("16179e7c-8d73-48ba-b300-4ea8a7a57859");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("c5368c88-7a5c-45c5-adaf-1080d4b064f9"),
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
                    Id = Guid.Parse("14fadf92-5cc3-4ed4-ac19-3139b26d0772"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "محكمة الاستئناف",
                    NameEn = "Court of Appeal",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("6bb3ab37-0c39-4475-9cfc-884e21d9d699"),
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
                    Id = Guid.Parse("a0c62be8-6148-4375-ac7f-3f94dc91dabc"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "رقم الدعوى بالمحكمة الإدارية",
                    NameEn = "Administrative Court case number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("bfc342ed-e9ee-4d79-9afd-13468ca1fb21"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "رقم الدعوى بمحكمة الاستئناف",
                    NameEn = "Case number at the Court of Appeal",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("d99a5ffb-1114-4cad-9325-47818fcae7af"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "رقم الاعتراض بالمحكمة العليا",
                    NameEn = "Supreme Court case number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },

            };
        }
        #endregion

        #region القرارات
        private static List<SettingFilterColumn> DecisionsSeedSettingFilterColumns()
        {
            var filterId = Guid.Parse("2c8e4c22-b8c3-40b3-8c7b-e683ac374b36");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("7ada8ffa-f6b6-4ec0-a884-661731ac9ec4"),
                    SettingFilterId = filterId,
                    Index = 1,
                    NameAr = "رقم الدعوى",
                    NameEn = "Case Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("46eee1cd-b3eb-4c5d-9689-67f9ed9307e2"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "المحكمة العليا",
                    NameEn = "Supreme Court",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("1f030b11-a860-4f72-b725-2b3adc7dbbf0"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "عام الدعوى",
                    NameEn = "Year of the case",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("e5fb85ad-5373-44c9-8671-7d9f362d2d80"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "تاريخ صدور القرار",
                    NameEn = "Date of the decision",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("0c07beda-9940-4acf-9dd0-b0cb1d944969"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "رقم القرار",
                    NameEn = "Decision Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("619b58f6-827a-48df-896d-d8e07f65b73e"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "نص القرار",
                    NameEn = "Text of the Decision",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("5dad6a1c-f230-4cb6-b636-e3eff52abc04"),
                    SettingFilterId = filterId,
                    Index = 7,
                    NameAr = "ملف القرار",
                    NameEn = "Decision File",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                }
            };
        }
        #endregion

        #region قرارات معتمدة الإستخدام
        private static List<SettingFilterColumn> AuthorisedJudgmentsSeedSettingFilterColumns()
        {
            var filterId = Guid.Parse("42c93474-feb8-477b-8263-ad988ed23d40");
            return new List<SettingFilterColumn>
            {
                new SettingFilterColumn
                {
                    Id = Guid.Parse("e596729b-7699-4d70-8934-1fba8f2bfa17"),
                    SettingFilterId = filterId,
                    Index = 1,
                    NameAr = "رقم الدعوى",
                    NameEn = "Case Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("482e3af5-d71a-4df0-898e-19b7230905de"),
                    SettingFilterId = filterId,
                    Index = 2,
                    NameAr = "المحكمة العليا",
                    NameEn = "Supreme Court",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("c9d38b7b-77d3-4ae2-97dc-450f9c8f074a"),
                    SettingFilterId = filterId,
                    Index = 3,
                    NameAr = "عام الدعوى",
                    NameEn = "Year of the case",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("66562119-3237-4941-9b75-872a79bc251d"),
                    SettingFilterId = filterId,
                    Index = 4,
                    NameAr = "تاريخ صدور القرار",
                    NameEn = "Date of the decision",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                new SettingFilterColumn
                {
                    Id = Guid.Parse("fbc0cc4a-cd96-4798-861d-a17c108248f3"),
                    SettingFilterId = filterId,
                    Index = 5,
                    NameAr = "رقم القرار",
                    NameEn = "Decision Number",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("87a885bd-6559-4dcf-aa84-04c77db74e60"),
                    SettingFilterId = filterId,
                    Index = 6,
                    NameAr = "نص القرار",
                    NameEn = "Text of the Decision",
                    IsVisible = true,
                    IsSeed = true,
                    State = State.NotDeleted,
                    CreatedOn = DateTime.Now
                },
                 new SettingFilterColumn
                {
                    Id = Guid.Parse("19a97657-e771-4638-8212-91b09984f3db"),
                    SettingFilterId = filterId,
                    Index = 7,
                    NameAr = "ملف القرار",
                    NameEn = "Decision File",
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