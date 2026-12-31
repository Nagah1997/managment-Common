namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Put
{
    public class PutLKTransactionTypeCommand : IRequest<Result<PutLKTransactionTypeResponse>>
    {
        public PutLKTransactionTypeCommand(Guid id, PutLKTransactionTypeRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public PutLKTransactionTypeRequest dto { get; set; }

    }

}

