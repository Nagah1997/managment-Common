using _4EPlatform.Application.ClientHttp.BCoreSmart;
using _4EPlatform.Domain.Models.Chatbot;
using System.Text.Json;

namespace _4EPlatform.Application.Features.ChatbotFeature
{
    /// <summary>
    /// Sends a saved question to bcoresmart /chatbot and records the outcome on our side.
    /// Shared by the first send and by a retry, so both follow exactly the same rules.
    ///
    /// On success the question is marked Success and the response body is saved untouched as
    /// an assistant message. On failure the question is marked Failed and nothing else is
    /// added, so it can be retried later.
    ///
    /// The conversation keeps the session_id bcoresmart returns, and takes conversation_name as
    /// its title unless the user has renamed it or the chatbot already named it.
    /// </summary>
    public class ChatbotMessageSender(
        IBCoreSmartClient _bCoreSmartClient,
        IStringLocalizer<SharedResource> _stringLocalizer)
    {
        private const string Endpoint = "/chatbot";
        private const int FallbackTitleLength = 50;

        public async Task<ChatMessage?> SendAsync(
            ChatConversation conversation,
            ChatMessage question,
            IEnumerable<KeyValuePair<string, IFormFile>> files,
            CancellationToken cancellationToken)
        {
            var fields = new List<KeyValuePair<string, string?>>
            {
                new("question", question.Content),
                new("session_id", conversation.SessionId),
                new("bypass_cache", question.BypassCache is null ? null : question.BypassCache.Value ? "true" : "false")
            };

            var call = await _bCoreSmartClient.SendMultipartAsync(Endpoint, fields, files, cancellationToken);

            conversation.LastMessageAt = DateTime.Now;

            var body = call.IsSuccess ? TryParse(call.Content) : null;

            if (body is null || !IsSuccessBody(body.Value))
            {
                question.Status = ChatMessageStatus.Failed;
                SetFallbackTitle(conversation, question);
                return null;
            }

            question.Status = ChatMessageStatus.Success;

            var value = body.Value.TryGetProperty("value", out var v) && v.ValueKind == JsonValueKind.Object ? v : default;

            var sessionId = ReadString(value, "session_id");
            if (!string.IsNullOrWhiteSpace(sessionId))
                conversation.SessionId = sessionId;

            var conversationName = ReadString(value, "conversation_name");
            if (!string.IsNullOrWhiteSpace(conversationName) && conversation.TitleSource == ChatTitleSource.Fallback)
            {
                conversation.Title = conversationName;
                conversation.TitleSource = ChatTitleSource.Ai;
            }

            SetFallbackTitle(conversation, question);

            var answer = new ChatMessage
            {
                Id = Guid.NewGuid(),
                ConversationId = conversation.Id,
                QuestionId = question.Id,
                Role = ChatMessageRole.Assistant,
                Status = ChatMessageStatus.Success,
                RawResponse = call.Content
            };

            return answer;
        }

        /// <summary>
        /// Until the chatbot names the conversation, the first question (or a default title for a
        /// voice-only question) is used so the conversation can still be listed and searched.
        /// </summary>
        public void SetFallbackTitle(ChatConversation conversation, ChatMessage question)
        {
            if (!string.IsNullOrWhiteSpace(conversation.Title))
                return;

            var text = question.Content?.Trim();

            conversation.Title = string.IsNullOrWhiteSpace(text)
                ? _stringLocalizer["NewConversation"]
                : text.Length > FallbackTitleLength ? text[..FallbackTitleLength] + "…" : text;

            conversation.TitleSource = ChatTitleSource.Fallback;
        }

        /// <summary>bcoresmart may answer 200 with isSuccess false, which is still a failure.</summary>
        private static bool IsSuccessBody(JsonElement body)
            => !(body.TryGetProperty("isSuccess", out var isSuccess) && isSuccess.ValueKind == JsonValueKind.False);

        private static string? ReadString(JsonElement element, string name)
            => element.ValueKind == JsonValueKind.Object
               && element.TryGetProperty(name, out var property)
               && property.ValueKind == JsonValueKind.String
                ? property.GetString()
                : null;

        private static JsonElement? TryParse(string? content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return null;

            try
            {
                using var document = JsonDocument.Parse(content);
                return document.RootElement.Clone();
            }
            catch (JsonException)
            {
                return null;
            }
        }

        /// <summary>
        /// Turns a saved response back into JSON so it is returned as an object, not a string.
        /// A body that is not valid JSON is returned as a JSON string rather than dropped.
        /// </summary>
        public static JsonElement? ToJson(string? rawResponse)
        {
            if (rawResponse is null)
                return null;

            return TryParse(rawResponse) ?? JsonSerializer.SerializeToElement(rawResponse);
        }
    }
}
