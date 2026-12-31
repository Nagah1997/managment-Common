using _4EPlatform.Domain.Models.Chatbot;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _4EPlatForm.Infrastrucure.Configurations.ChatbotConfigration
{
    public class ChatMessageConfigration : GenricConfigration<ChatMessage, Guid>
    {
        public override void Configure(EntityTypeBuilder<ChatMessage> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.QuestionId);

            builder.HasMany(x => x.Attachments)
                   .WithOne(x => x.Message)
                   .HasForeignKey(x => x.MessageId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
