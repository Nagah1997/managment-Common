using MediatR;
using System;

namespace _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Commands.Delete
{
    public class DeleteDefaultUserCommand : IRequest<Result<DeleteDefaultUserResponse>>
    {
        public Guid Id { get; set; }
        public DeleteDefaultUserCommand(Guid id) => Id = id;
    }
}