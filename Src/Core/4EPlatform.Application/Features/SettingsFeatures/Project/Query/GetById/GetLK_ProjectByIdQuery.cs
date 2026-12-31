namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Query.GetById
{
    public class GetLK_ProjectByIdQuery : IRequest<Result<GetLK_ProjectByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetLK_ProjectByIdQuery(Guid id)
        {
            Id = id;
        }

    }
}
