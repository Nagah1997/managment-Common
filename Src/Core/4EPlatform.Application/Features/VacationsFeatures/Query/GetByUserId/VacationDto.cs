namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetByUserId
{
    public class VacationDto
    {
        public Guid VacationID { get; set; }
        public Guid UserId { get; set; }
        public UserVacationStatues? userVacationStatues { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? TitleName { get; set; }
        public string? Description { get; set; }

    }

}
