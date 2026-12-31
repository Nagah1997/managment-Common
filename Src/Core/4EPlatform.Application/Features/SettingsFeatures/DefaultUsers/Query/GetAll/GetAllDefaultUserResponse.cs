using System;

namespace _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Query.GetAll
{
    public class GetAllDefaultUserResponse: ResponsePagination

    {
        public List<DefaultUserDto> DefaultUsers { get; set; } = new List<DefaultUserDto>();

    }
}
