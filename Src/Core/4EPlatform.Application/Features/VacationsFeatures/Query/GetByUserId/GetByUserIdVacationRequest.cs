

namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetByUserId
{
    public class GetByUserIdVacationRequest
    {
       
        public List<UserVacationStatues>? UserVacationStatues { get; set; } = new List<UserVacationStatues>();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [PreventInjection]
        public string ? Scerch { get; set; }

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
