using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Query.GettAll;
using _4EPlatform.Application.Features.VacationsFeatures.Query.GetAll;
using ControlPanel.UserManagement.Protos;

namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetAllUserHaveVacation
{
    public class GetAllUserHaveVacationDto
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; }
        public string ThirdName { get; set; }
        public string SecondName { get; set; }
        public string FourthName { get; set; }
        public string UserName { get;  set; }

    }
}
