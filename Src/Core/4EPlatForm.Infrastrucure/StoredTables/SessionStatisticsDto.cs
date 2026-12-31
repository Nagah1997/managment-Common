namespace _4EPlatForm.Infrastrucure.StoredTables
{
    public class SessionStatisticsDto
    {
        public int TotalSessions { get; set; }
        public decimal SessionsChangePercent { get; set; }

        public decimal AttendanceRate { get; set; }
        public decimal AttendanceRateChangePercent { get; set; }

        public decimal AbsenceRate { get; set; }
        public decimal AbsenceRateChangePercent { get; set; }

        public decimal DelayRate { get; set; }
        public decimal DelayRateChangePercent { get; set; }
    }
}
