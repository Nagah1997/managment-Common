namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetReturnedJudgmentsList
{
    public class GetReturnedJudgmentsListResponse : ResponsePagination
    {
        public List<ReturnedJudgmentItemDto> Judgments { get; set; } = new();
    }
}
