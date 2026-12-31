namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Command.Delete
{
    public class DeleteSettingFilterColumnCommand : IRequest<Result<DeleteSettingFilterColumnResponse>>
    {

        public Guid Id { get; set; }
        public DeleteSettingFilterColumnCommand(Guid id)
        {
            Id = id;
        }


    }
}
