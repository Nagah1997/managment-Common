namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Query.GetAll
{
    public class GetAllTemplateDraftTypeRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public StudyType? StudyType { get; set; }
    }
}
