namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Cases
{
    public class CasesRequest
    {
        // Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Search
        [PreventInjection]
        public string? Search { get; set; }

        public List<TypeCase>? TypeCases { get; set; } // 1: Comming, 2: InProgress, 3: Archive

        // ===== Filter Modal =====

        public bool? IsClaimeds { get; set; }                    // صفة الديوان
        public List<Guid>? CaseStatusIds { get; set; }             // حالة القضية
        public List<Guid>? LKPleadingStageIds { get; set; }      // مرحلة الترافع / التنفيذ
        public List<CaseResult>? caseResults { get; set; }     // نتيجة القضية
        public List<CaseStatus>? CaseStatus { get; set; }               // الحالة النسبية
        public List<Guid>? UserIds { get; set; }                // فريق القضية
        public List<Guid>? LitigantIdId { get; set; } = new(); //الخصوم 
        public List<Guid>? LKLawsuitTypeId { get; set; }          // نوع الدعوة


        public List<PleadingStatus>? PleadingStatus { get; set; }     // حالة الترافع
        public List<ExecutionStatus>? ExecutionStatus { get; set; }   // حالة التنفيذ

        public DateTime? CreationDateFrom { get; set; }         // من تاريخ الانشاء
        public DateTime? CreationDateTo { get; set; }         // الي تاريخ الانشاء 
    }

 
}
