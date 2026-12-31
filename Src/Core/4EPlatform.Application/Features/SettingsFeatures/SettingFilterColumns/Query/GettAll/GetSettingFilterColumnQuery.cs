namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Query.GettAll
{
    public class GetAllByOrgTypeQuery : IRequest<Result<GetAllByOrgTypeResponse>>
    {
        public GetAllByOrgTypeRequest requestdto { get; set; }

        public GetAllByOrgTypeQuery(GetAllByOrgTypeRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }
}
