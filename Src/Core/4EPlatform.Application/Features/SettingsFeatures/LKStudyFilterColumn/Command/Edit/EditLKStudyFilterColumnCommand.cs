namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Edit
{
    public class EditLKStudyFilterColumnCommand : IRequest<Result<EditLKStudyFilterColumnResponse>>
    {
        public EditLKStudyFilterColumnCommand(Guid id, EditLKStudyFilterColumnRequest dto)
        {
            Id = id;
            Dto = dto;
        }

        public Guid Id { get; set; }
        public EditLKStudyFilterColumnRequest Dto { get; set; }
    }
}
