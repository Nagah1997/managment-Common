namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Query.GetById
{
    public class SecretLevelByIdDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public int Weight { get; set; }
        public string Color { get; set; }
    }
}
