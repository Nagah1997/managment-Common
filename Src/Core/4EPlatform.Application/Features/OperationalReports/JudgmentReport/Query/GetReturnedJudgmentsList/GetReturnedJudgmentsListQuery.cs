namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetReturnedJudgmentsList
{
    public class GetReturnedJudgmentsListQuery : IRequest<Result<GetReturnedJudgmentsListResponse>>
    {
        public GetReturnedJudgmentsListQuery(GetReturnedJudgmentsListRequest request)
        {
            Request = request;
        }

        public GetReturnedJudgmentsListRequest Request { get; set; }
    }
}
