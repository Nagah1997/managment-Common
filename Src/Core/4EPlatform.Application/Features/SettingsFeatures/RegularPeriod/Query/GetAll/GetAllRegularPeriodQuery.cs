
namespace _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.GetAll
{
    public class GetAllRegularPeriodQuery : IRequest<Result<GetAllRegularPeriodResponse>>
    {
        public GetAllRegularPeriodRequest Request { get;  set; }

        public GetAllRegularPeriodQuery(GetAllRegularPeriodRequest request)
        {
            Request = request;
        }
    }
}
