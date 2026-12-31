using MediatR;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Command.Create
{
    public class CreateLKIdentityTypeCommand : IRequest<Result<CreateLKIdentityTypeResponse>>
    {
        public CreateLKIdentityTypeRequest Request { get; set; }

        public CreateLKIdentityTypeCommand(CreateLKIdentityTypeRequest request)
        {
            Request = request;
        }
    }
}