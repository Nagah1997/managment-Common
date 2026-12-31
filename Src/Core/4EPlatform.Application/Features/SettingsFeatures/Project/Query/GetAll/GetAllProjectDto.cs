namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Query.GetAll
{
    public class GetAllProjectDto
    {
        public Guid Id { get; set; }

        public string TitleAr { get; set; }
        public string? DesciptionAr { get; set; }
        public string TitleEn { get; set; }

        public string? DesciptionEn { get; set; }
        public DateTime CreateOn { get; set; }
        public bool IsSeed { get; set; }
    }
}
