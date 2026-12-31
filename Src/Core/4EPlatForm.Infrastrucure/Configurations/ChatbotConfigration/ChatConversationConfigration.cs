using _4EPlatform.Domain.Models.Chatbot;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _4EPlatForm.Infrastrucure.Configurations.ChatbotConfigration
{
    public class ChatConversationConfigration : GenricConfigration<ChatConversation, Guid>
    {
        public override void Configure(EntityTypeBuilder<ChatConversation> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Title).HasMaxLength(500);
            builder.Property(x => x.SessionId).HasMaxLength(200);

            builder.HasIndex(x => new { x.UserId, x.LastMessageAt });

            builder.HasMany(x => x.Messages)
                   .WithOne(x => x.Conversation)
                   .HasForeignKey(x => x.ConversationId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
