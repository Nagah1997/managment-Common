namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetReturnedJudgmentsList
{
    public class GetReturnedJudgmentsListRequest
    {
        public string? Search { get; set; }                         
        public JudgmentBlogType? BlogType { get; set; }               
        public JudgmentStageType? CurrentStageType { get; set; }      
        public JudgmentStageType? ReturnedToStageType { get; set; }  

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
