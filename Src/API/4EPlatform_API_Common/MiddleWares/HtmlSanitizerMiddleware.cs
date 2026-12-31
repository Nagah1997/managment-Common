using _4EPlatform.Application.Helpers.PdfServices;
using _4EPlatform_API_Common.Attributes;
using System.Security;
using System.Text;
using System.Text.Json;

namespace _4EPlatform_API_Common.MiddleWares
{
    public class HtmlSanitizerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHtmlSanitizerService _htmlSanitizerService;
        private readonly ILogger<HtmlSanitizerMiddleware> _logger;

        public HtmlSanitizerMiddleware(
            RequestDelegate next,
            IHtmlSanitizerService htmlSanitizerService,
            ILogger<HtmlSanitizerMiddleware> logger)
        {
            _next = next;
            _htmlSanitizerService = htmlSanitizerService;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var endpoint = context.GetEndpoint();
            var needsSanitization = endpoint?.Metadata
                .GetMetadata<RequireHtmlSanitizationAttribute>() != null;

            if (!needsSanitization)
            {
                await _next(context);
                return;
            }

            if ((context.Request.Method != HttpMethods.Post &&
                 context.Request.Method != HttpMethods.Put) ||
                !context.Request.ContentType?.Contains(
                    "application/json",
                    StringComparison.OrdinalIgnoreCase) == true)
            {
                await _next(context);
                return;
            }

            try
            {
                context.Request.EnableBuffering();

                string requestBody;
                using (var reader = new StreamReader(
                    context.Request.Body,
                    Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    leaveOpen: true))
                {
                    requestBody = await reader.ReadToEndAsync();
                    context.Request.Body.Position = 0;
                }

                if (string.IsNullOrWhiteSpace(requestBody))
                {
                    await _next(context);
                    return;
                }

                var (hasMalicious, maliciousDetails, sanitizedBody) =
                    CheckForMaliciousHtml(context, requestBody);

                if (hasMalicious)
                {
                    _logger.LogWarning(
                        "🚨 Malicious HTML detected and rejected for {Path}. Details: {Details}",
                        context.Request.Path,
                        maliciousDetails);

                    context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                    context.Response.ContentType = "application/json";

                    await context.Response.WriteAsync(JsonSerializer.Serialize(new
                    {
                        error = "MALICIOUS_HTML_DETECTED",
                        message = "The request contains malicious HTML content that is not allowed",
                        details = maliciousDetails,
                        path = context.Request.Path.ToString()
                    }));
                    return;
                }

                if (sanitizedBody != requestBody)
                {
                    _logger.LogInformation(
                        "✅ HTML sanitized for {Path} (benign changes only)",
                        context.Request.Path);

                    var sanitizedBytes = Encoding.UTF8.GetBytes(sanitizedBody);
                    context.Request.Body = new MemoryStream(sanitizedBytes);
                    context.Request.Body.Position = 0;
                    context.Request.ContentLength = sanitizedBytes.Length;
                }
            }
            catch (SecurityException ex)
            {
                _logger.LogWarning(
                    "🚨 Security threat detected for {Path}: {Message}",
                    context.Request.Path,
                    ex.Message);

                context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                context.Response.ContentType = "application/json";

                object errorDetails;
                try
                {
                    errorDetails = JsonSerializer.Deserialize<object>(ex.Message);
                }
                catch
                {
                    errorDetails = ex.Message;
                }

                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    error = "SECURITY_THREAT_DETECTED",
                    message = "تم رفض الطلب لاحتوائه على محتوى غير آمن",
                    details = errorDetails,
                    path = context.Request.Path.ToString()
                }));
                return;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex,
                    "Invalid JSON in request body for {Path}",
                    context.Request.Path);

                context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    error = "INVALID_JSON",
                    message = "The request body contains invalid JSON"
                }));
                return;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error processing HTML for {Path}",
                    context.Request.Path);

                context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    error = "HTML_PROCESSING_FAILED",
                    message = "Failed to process the HTML content"
                }));
                return;
            }

            await _next(context);
        }

        private (bool hasMalicious, string details, string sanitizedBody)
            CheckForMaliciousHtml(HttpContext context, string jsonBody)
        {
            try
            {
                using var jsonDoc = JsonDocument.Parse(jsonBody);
                var root = jsonDoc.RootElement;

                bool skip = root.TryGetProperty("skip", out var skipEl)
                    && skipEl.ValueKind == JsonValueKind.True;

                if (skip)
                {
                    return (false, null, jsonBody);
                }

                JsonElement htmlElement = default;
                bool hasHtmlField = false;
                string htmlKey = null;

                foreach (var property in root.EnumerateObject())
                {
                    if (property.Name.Equals("html", StringComparison.OrdinalIgnoreCase))
                    {
                        htmlElement = property.Value;
                        hasHtmlField = true;
                        htmlKey = property.Name;
                        break;
                    }
                }

                if (!hasHtmlField || htmlElement.ValueKind != JsonValueKind.String)
                    return (false, null, jsonBody);

                var originalHtml = htmlElement.GetString();

                if (string.IsNullOrWhiteSpace(originalHtml))
                    return (false, null, jsonBody);

                var maliciousPatterns = new List<(string pattern, string description)>
                {
                    (@"<script\b[^>]*>.*?</script>",         "Script tag detected"),
                    (@"javascript\s*:",                       "JavaScript: protocol detected"),
                    (@"(?:^|[\s<])on\w+\s*=",                "Event handler detected (onclick, onerror, etc.)"),
                    (@"<iframe\b[^>]*>",                      "Iframe tag detected"),
                    (@"<object\b[^>]*>",                      "Object tag detected"),
                    (@"<embed\b[^>]*>",                       "Embed tag detected"),
                    (@"<form\b[^>]*>",                        "Form tag detected"),
                    (@"expression\s*\(",                      "CSS expression detected"),
                    (@"vbscript\s*:",                         "VBScript protocol detected"),
                    (@"data\s*:.*?text/html",                 "Data:text/html protocol detected"),
                    (@"<link\b[^>]*import",                   "Link import detected"),
                    (@"<meta\b[^>]*http-equiv=['""]refresh",  "Meta refresh detected"),
                    (@"<applet\b[^>]*>",                      "Applet tag detected"),
                    (@"<frame\b[^>]*>",                       "Frame tag detected"),
                    (@"<frameset\b[^>]*>",                    "Frameset tag detected")
                };

                var foundMalicious = new List<string>();

                foreach (var (pattern, description) in maliciousPatterns)
                {
                    if (System.Text.RegularExpressions.Regex.IsMatch(
                            originalHtml,
                            pattern,
                            System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                            System.Text.RegularExpressions.RegexOptions.Singleline))
                    {
                        foundMalicious.Add(description);
                    }
                }

                if (foundMalicious.Any())
                {
                    var details = $"Found: {string.Join(", ", foundMalicious)}";
                    return (true, details, null);
                }

                var sanitizedHtml = _htmlSanitizerService.Sanitize(originalHtml);

                if (string.IsNullOrEmpty(sanitizedHtml) && !string.IsNullOrEmpty(originalHtml))
                    return (true, "Sanitization failed - HTML was completely removed", null);

                var jsonObject = JsonSerializer
                    .Deserialize<Dictionary<string, JsonElement>>(jsonBody);
                var sanitizedJson = new Dictionary<string, object>();

                foreach (var kvp in jsonObject)
                {
                    sanitizedJson[kvp.Key] = kvp.Key.Equals(
                        htmlKey,
                        StringComparison.OrdinalIgnoreCase)
                        ? sanitizedHtml
                        : JsonSerializer.Deserialize<object>(kvp.Value.GetRawText());
                }

                return (false, null, JsonSerializer.Serialize(sanitizedJson));
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to parse JSON for sanitization");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during HTML sanitization");
                throw;
            }
        }
    }
}