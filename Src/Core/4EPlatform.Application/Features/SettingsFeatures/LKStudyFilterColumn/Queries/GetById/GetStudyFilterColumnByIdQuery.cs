namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Queries.GetById
{
    public class GetStudyFilterColumnByIdQuery : IRequest<Result<GetStudyFilterColumnByIdResponse>>
    {
        public GetStudyFilterColumnByIdQuery(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}
