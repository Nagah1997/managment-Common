namespace _4EPlatform.Application.Features.VacationsFeatures.Command.DeleteVacation
{
    public class DeleteVacationCommand : IRequest<Result<DeleteVacationResponse>>
    {
        public DeleteVacationCommand(DeleteVacationRequest request)
        {
            Request = request;
        }

        public DeleteVacationRequest Request { get; set; }
    }
}
