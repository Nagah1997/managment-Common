using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Query.GettAll;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetByUserId
{
    public class GetByUserIdVacationQuery : IRequest<Result<GetByUserIdVacationResponse>>
    {
        public GetByUserIdVacationRequest requestdto { get; set; }
        public Guid UserId { get; internal set; }

        public GetByUserIdVacationQuery(GetByUserIdVacationRequest Requestdto , Guid userId)
        {
            requestdto = Requestdto;
            UserId = userId;
        }

    }

}
