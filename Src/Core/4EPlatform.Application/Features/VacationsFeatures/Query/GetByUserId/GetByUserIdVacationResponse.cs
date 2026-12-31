using _4EPlatform.Application.Features.VacationsFeatures.Query.GetAll;

namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetByUserId
{
    public class GetByUserIdVacationResponse :ResponsePagination
    {
        public UserDetails? UserInfo { get; set; } 

        public List<VacationDto> Vacations { get; set; } = new List<VacationDto>();
    }
}
