namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Query.GetById
{
    public class GetLKIdentityTypeByIdDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
    }
}