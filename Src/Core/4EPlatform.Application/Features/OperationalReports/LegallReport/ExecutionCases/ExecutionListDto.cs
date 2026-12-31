namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.ExecutionCases
{
    public class ExecutionListDto
    {
        public Guid CaseId { get; set; }
        public string? Code { get; set; }
        public string? CaseName { get; set; }
        public bool IsClaimed { get; set; }
        public int? CaseStatus { get; set; }
        public int? ExecutionStatus { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? LKLawsuitTypeId { get; set; }
        public Guid? RegulatoryDurationId { get; set; }
        public DateTime? FromRegulatoryDuration { get; set; }
        public DateTime? ToRegulatoryDuration { get; set; }
        public string? RegulatoryDurationName { get; set; }
        public decimal? RegulatoryDurationDays { get; set; }
        public int LitigationDays { get; set; }
        public DateTime? NextSessionDate { get; set; }
        public int? CaseResult { get; set; }

        public string? CaseCode { get; set; }
        public Guid? LKPleadingStageId { get; set; }
        public string? LKPleadingStageAr { get; set; }
        public string? LKPleadingStageEn { get; set; }
        public Guid? LkCaseStatusId { get; set; }
        public string? LkCaseStatusAr { get; set; }
        public string? LkCaseStatusEn { get; set; }
        public bool IsImplement { get; set; }

        public LawsuitTypeDto? LawsuitType { get; set; }
        public List<LitigantDto>? Litigants { get; set; }
        public List<TeamMemberDto>? TeamMembers { get; set; }
    }

    public class LawsuitTypeDto
    {
        public Guid? LawsuitTypeId { get; set; }
        public string? LawsuitTypeName { get; set; }
        public string? LawsuitTypeNameEn { get; set; }
    }

    public class LitigantDto
    {
        public Guid? PersonId { get; set; }
        public string? Name { get; set; }
        public string? IdentityNumber { get; set; }
        public string? PhoneNumber { get; set; }
        public int? PersonType { get; set; }
    }

    public class TeamMemberDto
    {
        public Guid? UserId { get; set; }
        public string? FullName { get; set; }
        public string? UserName { get; set; }
        public string? ImageUrl { get; set; }
        public int? TeamMemberType { get; set; }
        public int MemberProgress { get; set; }
    }
}
