namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Cases
{
    public class GetAllCasesSqlDto
    {
        public string? Id { get; set; }
        public string? Code { get; set; }
        public string? CaseName { get; set; }
        public bool? IsClaimed { get; set; }
        public int? PleadingStatus { get; set; }
        public int? ExecutionStatus { get; set; }
        public int? CaseStatus { get; set; }
        public decimal? LitigationDays { get; set; }
        //public string? CurrentCaseStatusId { get; set; }
        //public string? CurrentCaseStatusEn { get; set; }
        //public string? CurrentCaseStatusAr { get; set; }
        //public string? CurrentPleadingStageId { get; set; }
        //public string? CurrentPleadingStageEn { get; set; }
        //public string? CurrentPleadingStageAr { get; set; }
        //public string? LawsuitTypeId { get; set; }
        //public string? LawsuitTypeEn { get; set; }
        //public string? LawsuitTypeAr { get; set; }
        public int? CaseResult { get; set; }
        //public string? RegulatoryDurationNameAr { get; set; }
        //public string? RegulatoryDurationNameEn { get; set; }
        //public string? RegulatoryDurationNumberOfDays { get; set; }
        //public string? RegulatoryDurationType { get; set; }
        public string? CurrentOwners { get; set; }
        public string? TeamMembers { get; set; }
        public string? CasePersons { get; set; }

        public string? LawsuitTypeData { get; set; }
        public string? RegulatoryDurationData { get; set; }
        public string? CurrentPleadingStageData { get; set; }
        public string? CurrentCaseStatusData { get; set; }

        public DateTime? LawsuitDate { get; set; }
        public string? Defendant { get; set; }
        public string? HighData { get; set; }
        public DateTime? ArchiveData { get; set; }
        public DateTime? nextSessionDate { get; set; }

        public DateTime? FromRegulatoryDuration { get; set; }
        public DateTime? ToRegulatoryDuration { get; set; }

        public string? Judgment { get; set; }  //مختصر منطوق الحكم 

        public string? SummaryOfTheLawsuit { get; set; }
        public DateTime? JudgmentDate { get; set; }  //تاريخ الحكم 

        public string? JudgmentComment { get; set; }   // منطوق الحكم 

        public string? AppelData { get; set; }        // JSON بدون أقواس: { AppealDate, AppealNumber }  رقم الاستئناف

        public string? CaseCategories { get; set; }   // JSON Array: [{ CaseCategoryId }, ...]  // تصنيف الدعوى
        public string? CourtTypeData { get; set; }     //  
        public string? CaseDirectionData { get; set; }     //  

    }

}
