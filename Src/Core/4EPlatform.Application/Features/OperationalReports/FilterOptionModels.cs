namespace _4EPlatform.Application.Features.OperationalReports
{
    public class LegalReferenceIdOption
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string? Name { get; set; }
    }

    public class StudyReferenceIdOption
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
    }

    public class OrgOption
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }

    public class UserOption
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
    }

    public class SharesKpiDto
    {
        public int TotalShares { get; set; }
        public double? TotalShares_ChangePercent { get; set; }
        public double OnTimeReplyRate { get; set; }
        public double? OnTimeReplyRate_ChangePercent { get; set; }
        public double AverageReplyTime { get; set; }
        public double? AverageReplyTime_ChangePercent { get; set; }
        public int OverdueRepliesCount { get; set; }
        public double? OverdueRepliesCount_ChangePercent { get; set; }
    }
}
