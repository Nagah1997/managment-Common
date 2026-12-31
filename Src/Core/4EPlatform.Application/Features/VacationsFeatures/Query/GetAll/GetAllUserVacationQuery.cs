
namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetAll
{
    public class GetAllUserVacationQuery : IRequest<Result<GetAllUserVacationResponse>>
    {
        public GetAllUserVacationRequest requestdto { get; set; }

        public GetAllUserVacationQuery(GetAllUserVacationRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }

}
