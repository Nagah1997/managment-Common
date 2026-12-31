using ControlPanel.UserManagement.Protos;

namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetAll
{
    public class UserInfo
    {

        public string FirstName { get; set; }
        public string ThirdName { get; set; }
        public string SecondName { get; set; }
        public string FourthName { get; set; }
        public List<RoleDto> Roles { get; set; } = new List<RoleDto>();
        public string UserName { get; internal set; }





    }

}
