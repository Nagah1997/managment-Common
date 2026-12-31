namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Query.GetAll
{
    public class GetLKIdentityTypeQuery : IRequest<Result<GetAllLkIdentityTypeResponse>>
    {
        public GetAllLKIdentityTypeRequest requestdto { get; set; }

        public GetLKIdentityTypeQuery(GetAllLKIdentityTypeRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }
}
