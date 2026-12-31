namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Query.GetById
{
    public class GetLK_StudyDirectionByIdQuery : IRequest<Result<GetLK_StudyDirectionByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetLK_StudyDirectionByIdQuery(Guid id)
        {
            Id = id;
        }

    }
}
