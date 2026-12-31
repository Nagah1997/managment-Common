namespace _4EPlatform.Application.Features.VacationsFeatures.Command.EditVacation
{
    public class EditVacationRequest
    {
        public Guid VacationId { get; set; }

        [PreventInjection]
        public string? TitleName { get; set; }

        public DateTime? NewStartDate { get; set; }
        public DateTime? NewEndDate { get; set; }

    }
}
