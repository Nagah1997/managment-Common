using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Put;
using _4EPlatform.Domain.Models.LookUp;

namespace _4EPlatform.Application.Mappings
{
    public partial class MappingProfile
    {
        public void LKTransactionTypeMapping()
        {
            CreateMap<PostLKTransactionTypeRequest, LKTransactionType>();
            CreateMap<PutLKTransactionTypeRequest, LKTransactionType>();


        }
    }
}