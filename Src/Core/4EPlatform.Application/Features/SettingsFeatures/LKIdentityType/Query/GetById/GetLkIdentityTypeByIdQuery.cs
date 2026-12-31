using _4EPlatform.Application.Features.SettingsFeatures.LkIdentityType.Query.GetById;
using MediatR;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Query.GetById
{
    public class GetLKIdentityTypeByIdQuery: IRequest<Result<GetLkIdentityTypeByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetLKIdentityTypeByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}