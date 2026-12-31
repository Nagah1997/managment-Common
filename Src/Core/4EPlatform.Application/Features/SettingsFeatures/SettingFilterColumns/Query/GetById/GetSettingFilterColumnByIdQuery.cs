namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Query.GetById
{
    public class GetSettingFilterColumntByIdQuery : IRequest<Result<GetSettingFilterColumnByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetSettingFilterColumntByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
