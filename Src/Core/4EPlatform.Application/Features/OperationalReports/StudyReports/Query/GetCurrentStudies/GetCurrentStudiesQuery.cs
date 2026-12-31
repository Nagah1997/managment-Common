namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetCurrentStudies
{
    public class GetCurrentStudiesQuery : IRequest<Result<GetCurrentStudiesResponse>>
    {
        public GetCurrentStudiesQuery(GetCurrentStudiesRequest request)
        {
            Request = request;
        }

        public GetCurrentStudiesRequest Request { get; set; }
    }
}
