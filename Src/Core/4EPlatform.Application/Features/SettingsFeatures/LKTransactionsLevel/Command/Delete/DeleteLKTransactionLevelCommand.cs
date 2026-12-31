namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Delete
{
    public class DeleteLKTransactionLevelCommand : IRequest<Result<DeleteLKTransactionLevelResponse>>
    {

        public Guid Id { get; set; }
        public DeleteLKTransactionLevelCommand(Guid id)
        {
            Id = id;
        }

    }
}
