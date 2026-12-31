
using _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.Dto;

namespace _4EPlatform.Application.Features.SettingsFeatures.RegularPeriod.Query.GetById
{
    public class GetRegularPeriodByIQuery : IRequest< Result<RegularPeriodDto>>
    {
        public Guid Id { get; set; }
        public GetRegularPeriodByIRequest Request { get; set; }

        public GetRegularPeriodByIQuery(GetRegularPeriodByIRequest request, Guid id)
        {
            Request = request;
            Id = id;
        }
    }
}
