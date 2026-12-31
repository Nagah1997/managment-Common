using _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Edit;
using _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Insert;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {
        public void LKStudyFilterColumnMapping()
        {
            CreateMap<InsertLKStudyFilterColumnRequest, Domain.Models.LookUp.LKStudyFilterColumn>();
            CreateMap<EditLKStudyFilterColumnRequest, Domain.Models.LookUp.LKStudyFilterColumn>();
        }
    }
}
