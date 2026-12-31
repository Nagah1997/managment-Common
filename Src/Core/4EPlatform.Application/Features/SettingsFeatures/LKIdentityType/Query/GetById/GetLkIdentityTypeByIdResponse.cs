using _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Query.GetById;

namespace _4EPlatform.Application.Features.SettingsFeatures.LkIdentityType.Query.GetById
{
    public class GetLkIdentityTypeByIdResponse
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
    }
}
