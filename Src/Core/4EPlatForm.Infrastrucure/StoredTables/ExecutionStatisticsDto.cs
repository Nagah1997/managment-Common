namespace _4EPlatForm.Infrastrucure.StoredTables
{
    public class ExecutionStatisticsDto
    {
        // ========================================
        // 1️⃣ قضايا التنفيذ المنتهية
        // ========================================
        public decimal FinishedExecutions { get; set; }
        public decimal FinishedExecutionsChangePercent { get; set; }

        // ========================================
        // 2️⃣ قضايا التنفيذ الجارية
        // ========================================
        public decimal OngoingExecutions { get; set; }
        public decimal OngoingExecutionsChangePercent { get; set; }

        // ========================================
        // 3️⃣ قضايا المنازعات
        // ========================================
        public decimal DisputeExecutions { get; set; }
        public decimal DisputeExecutionsChangePercent { get; set; }

        // ========================================
        // 4️⃣ عدد قضايا التنفيذ
        // ========================================
        public decimal TotalExecutions { get; set; }
        public decimal TotalExecutionsChangePercent { get; set; }
    }
}
