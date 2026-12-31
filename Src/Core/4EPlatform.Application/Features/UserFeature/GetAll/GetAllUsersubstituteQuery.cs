namespace _4EPlatform.Application.Features.UserFeature.GetAll
{
    public class GetAllUsersubstituteQuery : IRequest<Result<GetAllUsersubstituteResponse>>
    {
        public GetAllUsersubstituteRequest requestdto { get; set; }

        public GetAllUsersubstituteQuery(GetAllUsersubstituteRequest Requestdto)
        {
            requestdto = Requestdto;
        }


    }
}
