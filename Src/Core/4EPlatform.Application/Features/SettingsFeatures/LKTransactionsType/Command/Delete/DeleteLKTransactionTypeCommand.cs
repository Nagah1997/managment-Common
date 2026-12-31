namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Delete
{
    public class DeleteLKTransactionTypeCommand : IRequest<Result<DeleteLKTransactionTypeResponse>>
    {

        public Guid Id { get; set; }
        public DeleteLKTransactionTypeCommand(Guid id)
        {
            Id = id;
        }

    }
}
