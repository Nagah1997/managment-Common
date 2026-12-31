namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Query.GetAll
{
    public class GetLKTeamMemberTypeQuery : IRequest<Result<GetAllLkTeamMemberTypeResponse>>
    {
        public GetAllLKTeamMemberTypeRequest requestdto { get; set; }

        public GetLKTeamMemberTypeQuery(GetAllLKTeamMemberTypeRequest Requestdto)
        {
            requestdto = Requestdto;
        }


    }
}
