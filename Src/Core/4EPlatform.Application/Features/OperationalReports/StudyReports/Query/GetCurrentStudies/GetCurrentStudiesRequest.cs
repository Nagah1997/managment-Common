namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetCurrentStudies
{
    public class GetCurrentStudiesRequest
    {
        public int? StudyType { get; set; }
        public int? StudyStatus { get; set; }
        public Guid? TransactionTypeId { get; set; }     // طبيعة المعاملة
        public int? StudyWeight { get; set; }
        public DateTime? FinalDateTo { get; set; }        // تاريخ الرد النهائي
        public Guid? StudyDirectionId { get; set; }       // جهة الدراسة
        public Guid? TransactionLevelId { get; set; }     // درجة المعالجة
        public Guid? SecretLevelId { get; set; }          // درجة السرية
        public string? Search { get; set; }               // بحث برقم أو عنوان الدراسة

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
