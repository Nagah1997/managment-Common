namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Query.GetById
{
    public class GetLK_TemplateDraftByIdQuery : IRequest<Result<GetLK_TemplateDraftByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetLK_TemplateDraftByIdQuery(Guid id)
        {
            Id = id;
        }

    }
}
