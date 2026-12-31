using _4EPlatform.Domain.Models.Chatbot;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _4EPlatForm.Infrastrucure.Configurations.ChatbotConfigration
{
    public class ChatMessageAttachmentConfigration : GenricConfigration<ChatMessageAttachment, Guid>
    {
        public override void Configure(EntityTypeBuilder<ChatMessageAttachment> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name).HasMaxLength(500);
            builder.Property(x => x.Path).HasMaxLength(1000);
            builder.Property(x => x.ContentType).HasMaxLength(200);
        }
    }
}
