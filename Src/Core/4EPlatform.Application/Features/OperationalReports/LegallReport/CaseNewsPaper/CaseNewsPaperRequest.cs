namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.CaseNewsPaper
{
    public class CaseNewsPaperRequest
    {

        // Search
        [PreventInjection]
        public string? Search { get; set; }


        // 3. التصفح (Pagination) - مهم جداً لاستخدامه مع الـ SQL
        public int PageNumber { get; set; } = 1;              // رقم الصفحة (افتراضي 1)
        public int PageSize { get; set; } = 10;               // عدد العناصر في الصفحة (افتراضي 10)


        // 1. الفلاتر الأساسية
        public List<int>? CaseStatus { get; set; }            // قائمة بحالات القضية (مثل 3, 31)
        public int? caseNewsPaperType { get; set; }           // نوع المذكرة
        public List<Guid>? CaseId { get; set; }               // قائمة بأرقام القضايا (GUIDs)
        public List<Guid>? CreateBy { get; set; }             // قائمة بأرقام من قام بالإنشاء (GUIDs)

        // 2. النطاق الزمني
        public DateTime? FormData { get; set; }               // تاريخ البداية (من)
        public DateTime? ToDate { get; set; }                 // تاريخ النهاية (إلى)

     

    }

 
}
