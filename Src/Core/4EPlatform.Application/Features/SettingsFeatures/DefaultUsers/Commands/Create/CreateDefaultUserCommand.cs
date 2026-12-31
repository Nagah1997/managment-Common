namespace _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Commands.Create
{
 public class CreateLkUpdateDefaultUserCommand : IRequest<Result<CreateDefaultUserResponse>>
    {
        public CreateDefaultUserRequest Request { get; set; }
    }
}