namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.ExecutionCases
{
    public class ExecutionListSqlDto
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

        public string? LawsuitTypeData { get; set; }
        public string? Litigants { get; set; }
        public string? TeamMembers { get; set; }
    }
}
