namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetReturnedJudgmentsList
{
    public class ReturnedJudgmentItemDto
    {
        public Guid Id { get; set; }
        public Guid JudgmentId { get; set; }
        public string NumberOfJudgment { get; set; } = null!;
        public JudgmentBlogType? JudgmentType { get; set; }

        public JudgmentStageType? ReturnedFromStageType { get; set; }
        public Guid? ReturnedFromUserId { get; set; }
        public string? ReturnedFromUserName { get; set; }

        public JudgmentStageType? ReturnedToStageType { get; set; }
        public Guid? ReturnedToUserId { get; set; }
        public string? ReturnedToUserName { get; set; }

        public string? ReturnNote { get; set; }
        public DateTime ReturnedOn { get; set; }
    }
}
