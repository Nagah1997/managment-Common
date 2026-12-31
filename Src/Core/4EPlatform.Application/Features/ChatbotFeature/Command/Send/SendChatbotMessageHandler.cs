using _4EPlatform.Domain.Models.Chatbot;
using Microsoft.AspNetCore.Hosting;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.ChatbotFeature.Command.Send
{
    /// <summary>
    /// Saves the question with its files, sends it to the chatbot, then saves the answer.
    ///
    /// The question is committed before the remote call, so it is never lost even if the call
    /// fails or takes too long. Files are uploaded first: what is stored is exactly what was
    /// sent, and a retry can send the same files again.
    /// </summary>
    public class SendChatbotMessageHandler(
        IUnitOfWork _unitOfWork,
        ChatbotMessageSender _sender,
        IWebHostEnvironment _host,
        IConfiguration _configuration,
        IHttpContextAccessor _httpContextAccessor,
        IStringLocalizer<SharedResource> _stringLocalizer)
        : IRequestHandler<SendChatbotMessageCommand, Result<SendChatbotMessageResponse>>
    {
        private const string UploadFolder = "Chatbot";

        public async Task<Result<SendChatbotMessageResponse>> Handle(SendChatbotMessageCommand command, CancellationToken cancellationToken)
        {
            var request = command.Request;
            var userId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

            if (string.IsNullOrWhiteSpace(request.Question) && request.QuestionAudio is null)
                return Result<SendChatbotMessageResponse>.Error(_stringLocalizer["ChatbotQuestionRequired"]);

            ChatConversation conversation;

            if (request.ConversationId is { } conversationId)
            {
                var existing = await _unitOfWork.Repository<ChatConversation>()
                    .GetAllAsTracking(x => x.Id == conversationId && x.UserId == userId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existing is null)
                    return Result<SendChatbotMessageResponse>.Error(_stringLocalizer["NotFound"]);

                conversation = existing;
            }
            else
            {
                conversation = new ChatConversation
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    TitleSource = ChatTitleSource.Fallback,
                    LastMessageAt = DateTime.Now
                };
                await _unitOfWork.Repository<ChatConversation>().AddAsync(conversation);
            }

            var files = new List<KeyValuePair<string, IFormFile>>();
            if (request.File is not null)
                files.AddRange(request.File.Where(f => f is not null && f.Length > 0)
                                           .Select(f => new KeyValuePair<string, IFormFile>("file", f)));
            if (request.QuestionAudio is not null)
                files.Add(new("question_audio", request.QuestionAudio));

            var question = new ChatMessage
            {
                Id = Guid.NewGuid(),
                ConversationId = conversation.Id,
                Role = ChatMessageRole.User,
                Content = request.Question,
                BypassCache = request.BypassCache,
                Status = ChatMessageStatus.Pending
            };

            foreach (var file in files)
            {
                string path;
                try
                {
                    path = await Upload.UploadFileSmartAsync(file.Value, _host,  UploadFolder);
                }
                catch (InvalidOperationException ex)
                {
                    return Result<SendChatbotMessageResponse>.Error($"{file.Value.FileName}: {ex.Message}");
                }

                question.Attachments.Add(new ChatMessageAttachment
                {
                    Id = Guid.NewGuid(),
                    MessageId = question.Id,
                    Name = file.Value.FileName,
                    Path = path,
                    ContentType = file.Value.ContentType,
                    Type = file.Key == "question_audio" ? ChatAttachmentType.Audio : ChatAttachmentType.File
                });
            }

            conversation.LastMessageAt = DateTime.Now;
            _sender.SetFallbackTitle(conversation, question);
            await _unitOfWork.Repository<ChatMessage>().AddAsync(question);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var answer = await _sender.SendAsync(conversation, question, files, cancellationToken);

            if (answer is not null)
                await _unitOfWork.Repository<ChatMessage>().AddAsync(answer);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ChatbotResults.FromOutcome(conversation, question, answer, _stringLocalizer);
        }
    }
}
