namespace _4EPlatform.Application.Features.VacationsFeatures.Command.EditVacation
{
    public class EditVacationCommand : IRequest<Result<EditVacationResponse>>
    {
        public EditVacationCommand(EditVacationRequest request)
        {
            Request = request;
        }
        public EditVacationRequest Request { get; set; }

    }
}
