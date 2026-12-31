namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Insert
{
    public class InsertLKStudyFilterColumnCommand : IRequest<Result<InsertLKStudyFilterColumnResponse>>
    {
        public InsertLKStudyFilterColumnCommand(InsertLKStudyFilterColumnRequest dto)
        {
            Dto = dto;
        }

        public InsertLKStudyFilterColumnRequest Dto { get; set; }
    }
}
