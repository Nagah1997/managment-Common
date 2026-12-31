namespace _4EPlatform.Application.Features.UserFeature.Command.Delete
{
    public class DeleteUsersubstituteCommand : IRequest<Result<DeleteUsersubstituteResponse>>
    {

        public Guid Id { get; set; }
        public DeleteUsersubstituteCommand(Guid id)
        {
            Id = id;
        }

    }
}
