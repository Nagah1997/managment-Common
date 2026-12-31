namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Post
{
    public class PostLKTransactionLevelCommand : IRequest<Result<PostLKTransactionLevelResponse>>
    {
        public PostLKTransactionLevelRequest Dto { get; set; }

        public PostLKTransactionLevelCommand(PostLKTransactionLevelRequest dto)
        {
            Dto = dto;
        }


    }
}
