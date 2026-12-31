namespace _4EPlatForm.Infrastrucure.StoredTables
{
    public class JudgmentReportsReturnedJudgmentDto
    {
        public Guid Id { get; set; }
        public Guid JudgmentId { get; set; }
        public string NumberOfJudgment { get; set; } = null!;
        public int? JudgmentType { get; set; }

        public int? ReturnedFromStageType { get; set; }
        public Guid? ReturnedFromUserId { get; set; }
        public string? ReturnedFromUserName { get; set; }

        public int? ReturnedToStageType { get; set; }
        public Guid? ReturnedToUserId { get; set; }
        public string? ReturnedToUserName { get; set; }

        public string? ReturnNote { get; set; }
        public DateTime ReturnedOn { get; set; }

        public int TotalCount { get; set; }
    }
}
