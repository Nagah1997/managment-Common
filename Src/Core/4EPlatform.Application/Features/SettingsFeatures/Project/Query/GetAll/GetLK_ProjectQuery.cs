namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Query.GetAll
{
    public class GetLK_ProjectQuery : IRequest<Result<GetAllProjectResponse>>
    {
        public GetAllLK_ProjectRequest requestdto { get; set; }

        public GetLK_ProjectQuery(GetAllLK_ProjectRequest Requestdto)
        {
            requestdto = Requestdto;

        }
    }
}
