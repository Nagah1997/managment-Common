namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Cases
{
    public class CaseReportReportDto
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string? CaseName { get; set; }
        public bool IsClaimed { get; set; }
        public PleadingStatus? PleadingStatus { get; set; }
        public ExecutionStatus? ExecutionStatus { get; set; }
        public CaseStatus CaseStatus { get; set; }
        public decimal LitigationDays { get; set; }
        //public Guid? CurrentCaseStatusId { get; set; }
        //public string? CurrentCaseStatusEn { get; set; }
        //public string? CurrentCaseStatusAr { get; set; }

        //public Guid? CurrentPleadingStageId { get; set; }
        //public string? CurrentPleadingStageEn { get; set; }
        //public string? CurrentPleadingStageAr { get; set; }
        //public Guid? LawsuitTypeId { get; set; }
        //public string? LawsuitTypeEn { get; set; }
        //public string? LawsuitTypeAr { get; set; }

        public CaseRegulatoryDurationDto? caseRegulatoryDurationDto { get; set; }
        public CasePleadingStageDto? CasePleadingStageDto { get; set; }

        public LawsuitCaseTypeDto? LawsuitCaseTypeDto { get; set; }
        public CaselkCaseStatus? CaselkCaseStatus { get; set; }


        public CaseResult? CaseResult { get; set; }
        //public string? RegulatoryDurationNameAr { get; set; }
        //public string? RegulatoryDurationNameEn { get; set; }
        //public int? RegulatoryDurationNumberOfDays { get; set; }
        //public int? RegulatoryDurationType { get; set; }
        public List<CurrentOwners>? CurrentOwners { get; set; }
        public List<CaseTeamMemberDto>? TeamMembers { get; set; }
        public List<AllCasePersonDto>? CasePersons { get; set; }

        public DateTime? LawsuitDate { get; set; }
        public AllCasePersonDto? Defendant { get; set; }
        public HighDataDto? HighData { get; set; }

        public DateTime? ArchiveData { get; set; }

        public DateTime? nextSessionDate { get; set; }
        public DateTime? FromRegulatoryDuration { get; set; }
        public DateTime? ToRegulatoryDuration { get; set; }


        public string? Judgment { get; set; }  //مختصر منطوق الحكم 

        public string? SummaryOfTheLawsuit { get; set; }
        public DateTime? JudgmentDate { get; set; }  //تاريخ الحكم 

        public string? JudgmentComment { get; set; }   // منطوق الحكم 

        public AppelData? AppelData { get; set; }        //  رقم الاستئناف

        public List<AllCaseCategoryDto>? CaseCategories { get; set; }   //   // تصنيف الدعوى

        public CourtTypeDto? courtTypeDto { get; set; } = new();     // نوع المحكمة

        public CaseDirectionDto? caseDirectionDto { get; set; } = new();     // جهة القضية

    }
    public class CaseDirectionDto
    {
        public Guid? CaseDirectionId { get; set; }           // جهة القضية (Guid)
        public string? CaseDirectionEn { get; set; }        // جهة القضية 
        public string? CaseDirectionAr { get; set; }

    }
    public class LawsuitCaseTypeDto
    {
        public string? LawsuitTypeId { get; set; }
        public string? LawsuitTypeEn { get; set; }
        public string? LawsuitTypeAr { get; set; }
    }
    public class CaselkCaseStatus
    {
        public string? CurrentCaseStatusId { get; set; }
        public string? CaseStatusAr { get; set; }
        public string? CaseStatusEn { get; set; }
    }
    // 2️⃣ مرحلة صدور الحكم
    public class CasePleadingStageDto
    {
        public string? CurrentPleadingStageId { get; set; }
        public string? CurrentPleadingStageEn { get; set; }
        public string? CurrentPleadingStageAr { get; set; }
    }

    // 3️⃣ المدد النظامية
    public class CaseRegulatoryDurationDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public decimal? NumberOfDays { get; set; }
        public int? regulatoryDurationType { get; set; }
    }
    public class CurrentOwners
    {
        public Guid? CurrentOwnerId { get; set; }
        public string? CurrentOwnerName { get; set; }
        public string? CurrentOwnerImg { get; set; }
        public int? CurrentOwnerType { get; set; }
    }

    public class CaseTeamMemberDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public int Index { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }
        public int MemberWeight { get; set; }
        public bool IsActive { get; set; }
        public CaseMemberProgress CaseMemberProgress { get; set; }
    }

    public class AllCasePersonDto
    {
        public Guid Id { get; set; }
        public CasePersonType CasePersonType { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? IdentityNumber { get; set; }
    }
    public class HighDataDto
    {
        public DateTime? HighDate { get; set; }
        public string? HighNumber { get; set; }   // رقم الاعتراض 
    }
    public class AppelData
    {
        public string? AppealNumber { get; set; }        // رقم الاستئناف

        public DateTime? AppealDate { get; set; }        // تاريخ الاستئناف

    }

    public class AllCaseCategoryDto
    {
        public Guid CaseCategoryId { get; set; }
        public string? NameEn { get; set; }       
        public string? NameAr { get; set; }
    }

    public class CourtTypeDto
    {
        public Guid? CourtTypeId { get; set; }           // نوع المحكمة (Guid)
        public string? CourtTypeEn { get; set; }        // نوع المحكمة 
        public string? CourtTypeAr { get; set; }

    }
}
