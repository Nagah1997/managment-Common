using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Put;
using _4EPlatform.Domain.Models.LookUp;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {
        public void LKTransactionLevelMapping()
        {
            CreateMap<PostLKTransactionLevelRequest, LKTransactionLevel>();
            CreateMap<PutLKTransactionLevelRequest, LKTransactionLevel>();


        }
    }
}