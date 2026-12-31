using Ganss.Xss;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text.RegularExpressions;

namespace _4EPlatform.Application.Helpers.PdfServices
{
    public interface IHtmlSanitizerService
    {
        string Sanitize(string html);
    }

    public class HtmlSanitizerService : IHtmlSanitizerService
    {
        private readonly HtmlSanitizer _partialSanitizer;
        private readonly HtmlSanitizer _fullDocumentSanitizer;
        private readonly ILogger<HtmlSanitizerService> _logger;

        private static readonly Dictionary<string, string> DangerousPatterns = new()
        {
            { "<script",                  "Script injection" },
            { "javascript:",              "JavaScript protocol" },
            { "vbscript:",                "VBScript protocol" },
            { "file://",                  "File system access" },
            { "fetch(",                   "Fetch API usage" },
            { "xmlhttprequest",           "XHR usage" },
            { "eval(",                    "Eval usage" },
            { "document.cookie",          "Cookie access" },
            { "localstorage",             "LocalStorage access" },
            { "sessionstorage",           "SessionStorage access" },
            { "window.location",          "Redirect attempt" },
            { "onerror=",                 "Error event handler" },
            { "onload=",                  "Load event handler" },
            { "onclick=",                 "Click event handler" },
            { "onmouseover=",             "Mouse event handler" },
            { "<iframe",                  "IFrame injection" },
            { "<object",                  "Object injection" },
            { "<embed",                   "Embed injection" },
            { "169.254.169.254",          "AWS Metadata access" },
            { "metadata.google.internal", "GCP Metadata access" }
        };

        public HtmlSanitizerService(ILogger<HtmlSanitizerService> logger = null)
        {
            _logger = logger;

            _partialSanitizer = new HtmlSanitizer();
            ConfigurePartialSanitizer();

            _fullDocumentSanitizer = new HtmlSanitizer();
            ConfigureFullDocumentSanitizer();
        }

        public string Sanitize(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            try
            {
                DetectAndThrowIfThreat(html);

                if (IsFullHtmlDocument(html))
                {
                    _logger?.LogInformation("Auto-detected full HTML document");
                    return SanitizeFullDocument(html);
                }

                return SanitizePartial(html);
            }
            catch (SecurityException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Failed to sanitize HTML");
                return string.Empty;
            }
        }

        private void DetectAndThrowIfThreat(string html)
        {
            var threats = DetectThreats(html);

            if (!threats.Any())
                return;

            var errorDetails = threats.Select(threat =>
            {
                var pattern = DangerousPatterns
                    .FirstOrDefault(p => p.Value == threat);

                return new
                {
                    Reason = threat,
                    DetectedPattern = pattern.Key,
                    Description = GetThreatDescription(threat)
                };
            }).ToList();

            var logMessage = string.Join(" | ", errorDetails.Select(e =>
                $"[{e.Reason}] pattern: '{e.DetectedPattern}' - {e.Description}"));

            _logger?.LogWarning("Security threats detected: {Threats}", logMessage);

            throw new SecurityException(System.Text.Json.JsonSerializer.Serialize(new
            {
                Message = "تم رفض الطلب لاحتوائه على محتوى غير آمن",
                TotalThreats = errorDetails.Count,
                Threats = errorDetails.Select(e => new
                {
                    e.Reason,
                    e.DetectedPattern,
                    e.Description
                })
            }));
        }

        private static string GetThreatDescription(string threat) => threat switch
        {
            "Script injection" => "تم اكتشاف كود JavaScript خطير",
            "JavaScript protocol" => "تم اكتشاف رابط JavaScript",
            "VBScript protocol" => "تم اكتشاف رابط VBScript",
            "File system access" => "محاولة الوصول لملفات السيرفر",
            "Fetch API usage" => "محاولة إرسال طلبات HTTP من داخل الصفحة",
            "XHR usage" => "محاولة إرسال طلبات XMLHttpRequest",
            "Eval usage" => "محاولة تنفيذ كود ديناميكي",
            "Cookie access" => "محاولة الوصول للـ Cookies",
            "LocalStorage access" => "محاولة الوصول للـ LocalStorage",
            "SessionStorage access" => "محاولة الوصول للـ SessionStorage",
            "Redirect attempt" => "محاولة إعادة التوجيه",
            "Error event handler" => "تم اكتشاف Event Handler خطير",
            "Load event handler" => "تم اكتشاف Event Handler خطير",
            "Click event handler" => "تم اكتشاف Event Handler خطير",
            "Mouse event handler" => "تم اكتشاف Event Handler خطير",
            "IFrame injection" => "محاولة تضمين صفحة خارجية",
            "Object injection" => "محاولة تضمين Object خطير",
            "Embed injection" => "محاولة تضمين محتوى خارجي",
            "AWS Metadata access" => "محاولة الوصول لـ AWS Metadata",
            "GCP Metadata access" => "محاولة الوصول لـ GCP Metadata",
            _ => "محتوى غير مسموح به"
        };

        private List<string> DetectThreats(string html)
        {
            var threats = new List<string>();
            var lowerHtml = html.ToLower();

            foreach (var pattern in DangerousPatterns)
            {
                if (lowerHtml.Contains(pattern.Key.ToLower()))
                    threats.Add(pattern.Value);
            }

            return threats;
        }

        private string SanitizeFullDocument(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            try
            {
                var langValue = ExtractLang(html);
                var headContent = ExtractSection(html, "head");
                var bodyContent = ExtractSection(html, "body");

                var sanitizedHead = _fullDocumentSanitizer.Sanitize(headContent);
                var sanitizedBody = _fullDocumentSanitizer.Sanitize(bodyContent);

                var finalHtml = BuildFullDocument(langValue, sanitizedHead, sanitizedBody);

                return PreservePageRule(html, finalHtml);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Failed to sanitize full HTML document");
                return string.Empty;
            }
        }

        private string SanitizePartial(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            try
            {
                return _partialSanitizer.Sanitize(html);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Failed to sanitize partial HTML");
                return string.Empty;
            }
        }

        private static string ExtractLang(string html)
        {
            var match = Regex.Match(
                html,
                @"<html\s+lang=[""']([^""']+)[""']",
                RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : "ar";
        }

        private static string ExtractSection(string html, string tag)
        {
            var match = Regex.Match(
                html,
                $@"<{tag}[^>]*>(.*?)</{tag}>",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : "";
        }

        private static string BuildFullDocument(string lang, string head, string body)
        {
            return $@"<!DOCTYPE html>
<html lang=""{lang}"">
<head>
{head}
</head>
<body>
{body}
</body>
</html>";
        }

        private string PreservePageRule(string originalHtml, string sanitizedHtml)
        {
            try
            {
                var pageRuleMatch = Regex.Match(
                    originalHtml,
                    @"@page\s*\{[^}]*\}",
                    RegexOptions.IgnoreCase | RegexOptions.Singleline);

                if (!pageRuleMatch.Success)
                    return sanitizedHtml;

                var pageRule = pageRuleMatch.Value;
                var styleMatch = Regex.Match(
                    sanitizedHtml,
                    @"(<style[^>]*>)([\s\S]*?)(</style>)",
                    RegexOptions.IgnoreCase | RegexOptions.Singleline);

                if (!styleMatch.Success)
                    return sanitizedHtml;

                var openTag = styleMatch.Groups[1].Value;
                var existingStyle = styleMatch.Groups[2].Value;
                var closeTag = styleMatch.Groups[3].Value;

                if (existingStyle.Contains("@page"))
                    return sanitizedHtml;

                var newStyle = pageRule + "\n" + existingStyle;
                var replacement = openTag + newStyle + closeTag;

                return sanitizedHtml.Replace(styleMatch.Value, replacement);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Failed to preserve @page rule");
                return sanitizedHtml;
            }
        }

        private static bool IsFullHtmlDocument(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return false;

            var trimmed = html.TrimStart();

            return trimmed.StartsWith("<!DOCTYPE", StringComparison.OrdinalIgnoreCase)
                || trimmed.StartsWith("<html", StringComparison.OrdinalIgnoreCase);
        }

        private void ConfigurePartialSanitizer()
        {
            _partialSanitizer.AllowedSchemes.Clear();
            _partialSanitizer.AllowedSchemes.Add("http");
            _partialSanitizer.AllowedSchemes.Add("https");
            _partialSanitizer.AllowedSchemes.Add("mailto");

            var allowedTags = new[]
            {
                "p", "br", "strong", "em", "u", "s", "span", "div",
                "h1", "h2", "h3", "h4", "h5", "h6",
                "ul", "ol", "li",
                "table", "tr", "td", "th",
                "img", "a", "b", "i",
                "small", "mark", "blockquote", "pre", "code", "hr"
            };

            foreach (var tag in allowedTags)
                _partialSanitizer.AllowedTags.Add(tag);

            var dangerousTags = new[]
            {
                "script", "iframe", "object", "embed", "form",
                "input", "button", "textarea", "select", "option",
                "link", "meta", "base", "applet", "frame", "frameset",
                "svg", "math", "head", "body", "html"
            };

            foreach (var tag in dangerousTags)
                _partialSanitizer.AllowedTags.Remove(tag);

            var allowedAttributes = new[]
            {
                "href", "src", "alt", "title", "class", "id", "style",
                "width", "height", "align", "valign",
                "cellpadding", "cellspacing", "border",
                "cols", "rows", "colspan", "rowspan"
            };

            foreach (var attr in allowedAttributes)
                _partialSanitizer.AllowedAttributes.Add(attr);

            _partialSanitizer.RemovingAttribute += (sender, e) =>
            {
                var attrName = e.Attribute.Name.ToLower();

                if (attrName.StartsWith("on"))
                    return;

                if (IsUrlAttribute(e.Attribute.Name) && IsDangerousUrl(e.Attribute.Value))
                    return;

                e.Cancel = true;
            };

            _partialSanitizer.RemovingStyle += (sender, e) =>
            {
                if (IsDangerousStyle(e.Style.Value))
                    return;

                e.Cancel = true;
            };
        }

        private void ConfigureFullDocumentSanitizer()
        {
            _fullDocumentSanitizer.AllowedSchemes.Clear();
            _fullDocumentSanitizer.AllowedSchemes.Add("http");
            _fullDocumentSanitizer.AllowedSchemes.Add("https");
            _fullDocumentSanitizer.AllowedSchemes.Add("mailto");
            _fullDocumentSanitizer.AllowedSchemes.Add("data");

            var allowedTags = new[]
            {
                "meta", "link", "title", "base", "style",
                "div", "span", "p", "br", "hr",
                "h1", "h2", "h3", "h4", "h5", "h6",
                "strong", "b", "em", "i", "u", "s",
                "small", "mark", "blockquote", "pre", "code", "q", "cite",
                "ul", "ol", "li", "dl", "dt", "dd",
                "table", "thead", "tbody", "tfoot", "tr", "td", "th",
                "caption", "col", "colgroup",
                "img", "picture", "figure", "figcaption",
                "a", "nav", "header", "footer", "main",
                "section", "article", "aside",
                "details", "summary"
            };

            foreach (var tag in allowedTags)
                _fullDocumentSanitizer.AllowedTags.Add(tag);

            var dangerousTags = new[]
            {
                "script", "iframe", "object", "embed", "form",
                "input", "button", "textarea", "select", "option",
                "applet", "frame", "frameset", "svg", "math"
            };

            foreach (var tag in dangerousTags)
                _fullDocumentSanitizer.AllowedTags.Remove(tag);

            var allowedAttributes = new[]
            {
                "id", "class", "style", "href", "src", "alt", "title",
                "rel", "type", "media", "width", "height",
                "align", "valign", "cellpadding", "cellspacing", "border",
                "cols", "rows", "colspan", "rowspan",
                "name", "content", "charset", "contenteditable"
            };

            foreach (var attr in allowedAttributes)
                _fullDocumentSanitizer.AllowedAttributes.Add(attr);

            var allowedCssProperties = new[]
            {
                "color", "background", "background-color",
                "font", "font-family", "font-size", "font-weight", "font-style",
                "text-align", "text-decoration",
                "margin", "padding", "border",
                "width", "height", "max-width",
                "box-sizing", "display", "position", "direction",
                "size", "page-break-before", "page-break-after", "page-break-inside"
            };

            foreach (var prop in allowedCssProperties)
                _fullDocumentSanitizer.AllowedCssProperties.Add(prop);

            _fullDocumentSanitizer.RemovingAttribute += (sender, e) =>
            {
                var attrName = e.Attribute.Name.ToLower();

                // ← إزالة الـ event handlers
                if (attrName.StartsWith("on"))
                {
                    _logger?.LogWarning("Removed dangerous event handler: {Attribute}", attrName);
                    return;
                }

                // ← السماح بـ data-* attributes
                if (attrName.StartsWith("data-"))
                {
                    e.Cancel = true;
                    return;
                }

                if (IsUrlAttribute(e.Attribute.Name) && IsDangerousUrl(e.Attribute.Value))
                {
                    _logger?.LogWarning("Removed dangerous link: {Value}", e.Attribute.Value);
                    return;
                }

                e.Cancel = true;
            };

            _fullDocumentSanitizer.RemovingTag += (sender, e) =>
            {
                var tagName = e.Tag.TagName.ToLower();

                if (tagName is "script" or "iframe" or "object")
                {
                    _logger?.LogWarning("Removed dangerous tag: {Tag}", tagName);
                    return;
                }

                e.Cancel = true;
            };

            _fullDocumentSanitizer.RemovingStyle += (sender, e) =>
            {
                if (IsDangerousStyle(e.Style.Value))
                    return;

                e.Cancel = true;
            };
        }

        private static bool IsUrlAttribute(string attributeName) =>
            attributeName.Equals("href", StringComparison.OrdinalIgnoreCase) ||
            attributeName.Equals("src", StringComparison.OrdinalIgnoreCase);

        private static bool IsDangerousUrl(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            var lower = value.ToLower().Trim();

            return lower.StartsWith("javascript:") ||
                   lower.StartsWith("data:") ||
                   lower.StartsWith("file:") ||
                   lower.StartsWith("vbscript:") ||
                   lower.Contains("expression(");
        }

        private static bool IsDangerousStyle(string styleValue)
        {
            if (string.IsNullOrWhiteSpace(styleValue))
                return false;

            var lower = styleValue.ToLower();

            return lower.Contains("expression") ||
                   lower.Contains("javascript:") ||
                   lower.Contains("behavior") ||
                   lower.Contains("-moz-binding");
        }
    }
}