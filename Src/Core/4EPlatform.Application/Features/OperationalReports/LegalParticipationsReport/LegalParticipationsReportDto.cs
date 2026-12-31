namespace _4EPlatform.Application.Features.OperationalReports.LegalParticipationsReport
{
    public class LegalParticipationsReportDto
    {
        public string ShareNumber { get; set; }
        public int CreatedByRole { get; set; }
        public string? CaseName { get; set; }
        public string? CaseCode { get; set; }
        public string? PleadingType { get; set; }
        public string? UserName { get; set; }
        public string? UserImageUrl { get; set; }
        public List<string> OrgsNames { get; set; } = new List<string>();
        public DateTime ShareDate { get; set; }
        public int ReplyStatus { get; set; }
        public bool IsLate { get; set; }
        public int ReplyTimeHours { get; set; }
        public int ReminderSentCount { get; set; }
        public int CompletionStatementRequestedCount { get; set; }
        public DateTime? FinishDate { get; set; }
        public Guid? RefrencId { get; set; }
        public Guid? CreatedBy { get; set; }
    }
}
