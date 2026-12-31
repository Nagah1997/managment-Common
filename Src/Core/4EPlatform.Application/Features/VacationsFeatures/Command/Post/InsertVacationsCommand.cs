namespace _4EPlatform.Application.Features.VacationsFeatures.Command.Post
{
    public class InsertVacationsCommand : IRequest<Result<InsertVacationsResponse>>
    {
        public InsertVacationsRequest Dto { get; set; }

        public InsertVacationsCommand(InsertVacationsRequest dto)
        {
            Dto = dto;
        }


    }
}
