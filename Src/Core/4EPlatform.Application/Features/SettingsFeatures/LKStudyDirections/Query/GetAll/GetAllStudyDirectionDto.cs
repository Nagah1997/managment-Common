namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Query.GetAll
{
    public class GetAllStudyDirectionDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
