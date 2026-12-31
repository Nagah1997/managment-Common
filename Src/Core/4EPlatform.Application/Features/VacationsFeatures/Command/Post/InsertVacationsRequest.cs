

namespace _4EPlatform.Application.Features.VacationsFeatures.Command.Post
{
    public class InsertVacationsRequest
    {
        public Guid UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [PreventInjection]
        public string TitleName { get; set; }
        [PreventInjection]
        public string Description { get; set; }

    }
}
