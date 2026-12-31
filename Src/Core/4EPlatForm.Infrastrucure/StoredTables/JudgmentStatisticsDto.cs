namespace _4EPlatForm.Infrastrucure.StoredTables
{
    public class JudgmentStatisticsDto
    {
        // ========================================
        // 1️⃣ إجمالي الأحكام الصادرة
        // ========================================
        public int TotalJudgments { get; set; }
        public decimal TotalJudgmentsChangePercent { get; set; }

        // ========================================
        // 2️⃣ أحكام لصالح الديوان
        // ========================================
        public decimal ForBOGRate { get; set; }
        public decimal ForBOGRateChangePercent { get; set; }

        // ========================================
        // 3️⃣ أحكام ضد الديوان
        // ========================================
        public decimal AgainstBOGRate { get; set; }
        public decimal AgainstBOGRateChangePercent { get; set; }

        // ========================================
        // 4️⃣ متوسط مدة التقاضي
        // ========================================
        public decimal ? AvgLitigationDays { get; set; }
        public decimal ? AvgLitigationDaysChangePercent { get; set; }
    }
}
