namespace _4EPlatform.Application.Features.UserFeature.Command.Post
{
    public class InsertUsersubstituteCommand : IRequest<Result<InsertUsersubstituteResponse>>
    {
        public InsertUsersubstituteRequest Dto { get; set; }

        public InsertUsersubstituteCommand(InsertUsersubstituteRequest dto)
        {
            Dto = dto;
        }

    }
}
