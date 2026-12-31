using _4EPlatform.Application.Features.ChatbotFeature.Command.Send;
using _4EPlatform.Domain.Models.Chatbot;
using Microsoft.AspNetCore.Hosting;

namespace _4EPlatform.Application.Features.ChatbotFeature.Command.Retry
{
    /// <summary>
    /// Sends a failed question again, with the same text, files and audio it was saved with.
    /// The answer is linked to the original question, so no duplicate question is added.
    /// </summary>
    public class RetryChatbotMessageHandler(
        IUnitOfWork _unitOfWork,
        ChatbotMessageSender _sender,
        IWebHostEnvironment _host,
        IHttpContextAccessor _httpContextAccessor,
        IStringLocalizer<SharedResource> _stringLocalizer)
        : IRequestHandler<RetryChatbotMessageCommand, Result<SendChatbotMessageResponse>>
    {
        public async Task<Result<SendChatbotMessageResponse>> Handle(RetryChatbotMessageCommand command, CancellationToken cancellationToken)
        {
            var userId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

            var question = await _unitOfWork.Repository<ChatMessage>()
                .GetAllAsTracking(x => x.Id == command.QuestionId
                                    && x.Role == ChatMessageRole.User
                                    && x.Conversation.UserId == userId)
                .Include(x => x.Conversation)
                .Include(x => x.Attachments)
                .FirstOrDefaultAsync(cancellationToken);

            if (question is null)
                return Result<SendChatbotMessageResponse>.Error(_stringLocalizer["NotFound"]);

            if (question.Status != ChatMessageStatus.Failed)
                return Result<SendChatbotMessageResponse>.Error(_stringLocalizer["ChatbotMessageNotFailed"]);

            var streams = new List<Stream>();
            try
            {
                var files = new List<KeyValuePair<string, IFormFile>>();

                foreach (var attachment in question.Attachments)
                {
                    var fullPath = ToPhysicalPath(attachment.Path);
                    if (!System.IO.File.Exists(fullPath))
                        return Result<SendChatbotMessageResponse>.Error(_stringLocalizer["ChatbotAttachmentMissing"]);

                    var stream = System.IO.File.OpenRead(fullPath);
                    streams.Add(stream);

                    files.Add(new(
                        attachment.Type == ChatAttachmentType.Audio ? "question_audio" : "file",
                        new FormFile(stream, 0, stream.Length, attachment.Type == ChatAttachmentType.Audio ? "question_audio" : "file", attachment.Name)
                        {
                            Headers = new HeaderDictionary(),
                            ContentType = attachment.ContentType ?? "application/octet-stream"
                        }));
                }

                var conversation = question.Conversation;
                var answer = await _sender.SendAsync(conversation, question, files, cancellationToken);

                if (answer is not null)
                    await _unitOfWork.Repository<ChatMessage>().AddAsync(answer);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return ChatbotResults.FromOutcome(conversation, question, answer, _stringLocalizer);
            }
            finally
            {
                foreach (var stream in streams)
                    await stream.DisposeAsync();
            }
        }

        /// <summary>Saved paths look like "wwwroot/Uploads/Chatbot/x.pdf", relative to the content root.</summary>
        private string ToPhysicalPath(string savedPath)
        {
            const string webRootPrefix = "wwwroot/";
            var relative = savedPath.StartsWith(webRootPrefix, StringComparison.OrdinalIgnoreCase)
                ? savedPath[webRootPrefix.Length..]
                : savedPath;

            return Path.Combine(_host.WebRootPath, relative.Replace('/', Path.DirectorySeparatorChar));
        }
    }
}
