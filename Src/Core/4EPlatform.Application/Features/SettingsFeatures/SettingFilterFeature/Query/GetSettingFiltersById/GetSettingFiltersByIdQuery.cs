

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Query.GetSettingFilterById
{
    public class GetSettingFilterByIdQuery : IRequest<Result<GetSettingFilterByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetSettingFilterByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
