namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Query.GetAll
{
    public class GetLK_StudyDirectionQuery : IRequest<Result<GetAllLkStudyDirectionResponse>>
    {
        public GetAllLK_StudyDirectionRequest requestdto { get; set; }

        public GetLK_StudyDirectionQuery(GetAllLK_StudyDirectionRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }
}
