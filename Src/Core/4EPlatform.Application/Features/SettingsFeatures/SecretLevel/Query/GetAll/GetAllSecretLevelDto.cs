namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Query.GetAll
{
    public class GetAllSecretLevelDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string Color { get; set; }
        public int Weight { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
