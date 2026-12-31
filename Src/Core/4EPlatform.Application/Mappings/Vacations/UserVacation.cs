
using _4EPlatform.Application.Features.VacationsFeatures.Command.Post;
using _4EPlatform.Domain.Models.Vacations;

namespace _4EPlatform.Application.Mappings
{ 
    public partial class MappingProfile
    {
        public void Vacationsapping()
        {

            CreateMap<InsertVacationsRequest,UserVacation>();

        }
    }

}