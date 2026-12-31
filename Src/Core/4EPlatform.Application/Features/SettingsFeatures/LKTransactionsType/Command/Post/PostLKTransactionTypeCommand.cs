namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Post
{
    public class PostLKTransactionTypeCommand : IRequest<Result<PostLKTransactionTypeResponse>>
    {
        public PostLKTransactionTypeRequest Dto { get; set; }

        public PostLKTransactionTypeCommand(PostLKTransactionTypeRequest dto)
        {
            Dto = dto;
        }

    }
}
