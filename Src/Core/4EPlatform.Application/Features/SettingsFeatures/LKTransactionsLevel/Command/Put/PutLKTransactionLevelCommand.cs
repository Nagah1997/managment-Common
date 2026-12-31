namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Put
{
    public class PutLKTransactionLevelCommand : IRequest<Result<PutLKTransactionLevelResponse>>
    {
        public PutLKTransactionLevelCommand(Guid id, PutLKTransactionLevelRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public PutLKTransactionLevelRequest dto { get; set; }

    }
}
