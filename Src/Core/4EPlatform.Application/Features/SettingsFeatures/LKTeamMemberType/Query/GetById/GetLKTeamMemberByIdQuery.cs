namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Query.GetById
{
    public class GetLKTeamMemberByIdQuery : IRequest<Result<GetLKTeamMemberTypeByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetLKTeamMemberByIdQuery(Guid id)
        {
            Id = id;
        }

    }
}
