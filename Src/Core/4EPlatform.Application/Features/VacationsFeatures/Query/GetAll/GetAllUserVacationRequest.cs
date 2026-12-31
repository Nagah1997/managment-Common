

namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetAll
{
    public class GetAllUserVacationRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public List<UserVacationStatues>? UserVacationStatues { get; set; } = new List<UserVacationStatues>();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public List<Guid>? UserIds { get; set; } = new List<Guid>();
        public List<Guid>? RoleIds { get; set; } = new List<Guid>();

        [PreventInjection]
        public string ? userName { get; set; }
    }
}
