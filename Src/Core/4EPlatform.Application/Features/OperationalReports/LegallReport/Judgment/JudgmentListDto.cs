namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Judgment
{






    // ============================================================
    // DTO الرئيسي
    // ============================================================
    public class JudgmentListDto
    {
        // ========================================
        // معلومات القضية
        // ========================================
        public Guid CaseId { get; set; }
        public string? CaseCode { get; set; }
        public string? CaseName { get; set; }
        public int? CaseStatus { get; set; }
        public bool IsClaimed { get; set; }
        public int? CaseResult { get; set; }
        public decimal? LitigationDays { get; set; }
        public LawsuitJudgmentTypeDto? LawsuitType { get; set; }

        // ========================================
        // معلومات الحكم
        // ========================================
        public string? JudgmentNumber { get; set; }
        public DateTime? JudgmentDate { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public string? JudgmentComment { get; set; }
        public DateTime? CaseCreatedOn { get; set; }

        // ========================================
        // ✅ Objects بدلاً من Strings
        // ========================================
        public JudgmentPleadingStageDto? PleadingStage { get; set; }
        public JudgmentRegulatoryDurationDto? RegulatoryDuration { get; set; }
        public List<JudgmentTeamMmberDto>? MmberDtos { get; set; }
        public List<JudgmentLitigantJudgmentDto>? Litigants { get; set; }
        public JudgmentFileDto? JudgmentFile { get; set; }
        public JudgmentCurrentOwnerDto? CurrentOwner { get; set; }
    }

    // ============================================================
    // DTOs للـ JSON Objects
    // ============================================================

    // 1️⃣ نوع الدعوى
    public class LawsuitJudgmentTypeDto
    {
        public Guid? LawsuitTypeId { get; set; }
        public string? LawsuitTypeName { get; set; }
        public string? LawsuitTypeNameEn { get; set; }
    }

    // 2️⃣ مرحلة صدور الحكم
    public class JudgmentPleadingStageDto
    {
        public Guid? PleadingStageId { get; set; }
        public string? PleadingStageName { get; set; }
        public string? PleadingStageNameEn { get; set; }
        public int? PleadingType { get; set; }
    }

    // 3️⃣ المدد النظامية
    public class JudgmentRegulatoryDurationDto
    {
        public Guid? RegulatoryDurationId { get; set; }
        public string? RegulatoryDurationNameAr { get; set; }
        public string? RegulatoryDurationNameEn { get; set; }
        public decimal? NumberOfDays { get; set; }
    }

    // 4️⃣ 
    public class JudgmentTeamMmberDto
    {
        public Guid? UserId { get; set; }
        public string? FullName { get; set; }
        public string? UserName { get; set; }
        public string? ImageUrl { get; set; }
        public int? TeamMemberType { get; set; }
    }

    // 5️⃣ الخصوم
    public class JudgmentLitigantJudgmentDto
    {
        public Guid? PersonId { get; set; }
        public string? Name { get; set; }
        public string? IdentityNumber { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PersonType { get; set; }
    }

    // 6️⃣ ملف الحكم
    public class JudgmentFileDto
    {
        public Guid? AttachmentId { get; set; }
        public string? FileName { get; set; }
        public string? FileUrl { get; set; }
        public string? Description { get; set; }
    }

    // 7️⃣ المسؤول الحالي
    public class JudgmentCurrentOwnerDto
    {
        public Guid? UserId { get; set; }
        public string? FullName { get; set; }
        public string? UserName { get; set; }
        public string? ImageUrl { get; set; }
        public int? TeamMemberType { get; set; }
    }


    public class JudgmentListSqlDto
    {
        // ========================================
        // معلومات القضية
        // ========================================
        public Guid? CaseId { get; set; }
        public string? CaseCode { get; set; }
        public string? CaseName { get; set; }
        public int? CaseStatus { get; set; }
        public bool IsClaimed { get; set; }
        public int? CaseResult { get; set; }
        public decimal? LitigationDays { get; set; }

        // ========================================
        // معلومات الحكم
        // ========================================
        public string? JudgmentNumber { get; set; }
        public DateTime? JudgmentDate { get; set; }
        //public DateTime? ReceivedDate { get; set; }

        public DateTime? CaseCreatedOn { get; set; }


        public string? JudgmentComment { get; set; }

        // ========================================
        // JSON Strings (من SQL)
        // ========================================
        public string? LawsuitTypeData { get; set; }
        public string? PleadingStageData { get; set; }
        public string? RegulatoryDurationData { get; set; }
        public string? Representatives { get; set; }
        public string? Litigants { get; set; }
        public string? JudgmentFile { get; set; }
        public string? CurrentOwner { get; set; }
    }
}
