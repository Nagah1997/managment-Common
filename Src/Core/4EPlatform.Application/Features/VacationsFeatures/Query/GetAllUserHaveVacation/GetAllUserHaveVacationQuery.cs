
namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetAllUserHaveVacation
{
    public class GetAllUserHaveVacationQuery : IRequest<Result<GetAllUserHaveVacationResponse>>
    {
        public GetAllUserHaveVacationRequest requestdto { get; set; }

        public GetAllUserHaveVacationQuery(GetAllUserHaveVacationRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }

}
