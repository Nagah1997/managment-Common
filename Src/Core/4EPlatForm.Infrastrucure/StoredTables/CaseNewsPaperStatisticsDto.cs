namespace _4EPlatForm.Infrastrucure.StoredTables
{
    public class CaseNewsPaperStatisticsDto
    {
        // ========================================
        // 1️⃣ متوسط زمن الإنجاز
        // ========================================
        public decimal AvgCompletionDays { get; set; }
        public decimal AvgCompletionDaysChangePercent { get; set; }

        // ========================================
        // 2️⃣ المذكرات قيد العمل
        // ========================================
        public int PendingMemorandums { get; set; }
        public decimal PendingMemorandumsChangePercent { get; set; }

        // ========================================
        // 3️⃣ المذكرات المعتمدة
        // ========================================
        public int ApprovedMemorandums { get; set; }
        public decimal ApprovedMemorandumsChangePercent { get; set; }

        // ========================================
        // 4️⃣ إجمالي المذكرات
        // ========================================
        public int TotalMemorandums { get; set; }
        public decimal TotalMemorandumsChangePercent { get; set; }
    }
}
