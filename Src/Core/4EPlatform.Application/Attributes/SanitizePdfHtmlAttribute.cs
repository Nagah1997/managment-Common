using _4EPlatform.Application.Helpers.PdfServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace _4EPlatform_API_Common.Attributes
{
    /// <summary>
    /// Attribute مخصص لتطهير HTML في PDF Endpoints فقط
    /// يوضع على Actions التي تستقبل HTML من المستخدم
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class SanitizePdfHtmlAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // الحصول على الخدمات من HttpContext
            var sanitizerService = context.HttpContext.RequestServices
                .GetRequiredService<IHtmlSanitizerService>();

            var logger = context.HttpContext.RequestServices
                .GetRequiredService<ILogger<SanitizePdfHtmlAttribute>>();

            try
            {
                // البحث في جميع الـ action arguments عن HTML مدخل
                foreach (var kvp in context.ActionArguments)
                {
                    // حالة 1: الـ argument هو PdfRequest Model
                    if (kvp.Value is _4EPlatform.Application.Helpers.PdfConverter.PdfRequest pdfRequest)
                    {
                        if (!string.IsNullOrWhiteSpace(pdfRequest.Html))
                        {
                            var originalHtml = pdfRequest.Html;
                            pdfRequest.Html = sanitizerService.Sanitize(pdfRequest.Html);

                            if (originalHtml != pdfRequest.Html)
                            {
                                logger.LogWarning(
                                    "⚠️ Malicious HTML detected and sanitized in action: {ActionName}",
                                    context.ActionDescriptor.DisplayName);
                            }
                        }
                    }
                    // حالة 2: الـ argument هو string مباشر اسمه html
                    else if (kvp.Value is string htmlString &&
                             kvp.Key.Equals("html", StringComparison.OrdinalIgnoreCase))
                    {
                        var original = htmlString;
                        context.ActionArguments[kvp.Key] = sanitizerService.Sanitize(htmlString);

                        if (original != (string)context.ActionArguments[kvp.Key])
                        {
                            logger.LogWarning(
                                "⚠️ Malicious HTML detected and sanitized in action: {ActionName}",
                                context.ActionDescriptor.DisplayName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "❌ Error sanitizing HTML in action: {ActionName}",
                    context.ActionDescriptor.DisplayName);

                // رفض الطلب في حالة وجود خطأ في التطهير
                context.Result = new BadRequestObjectResult(new
                {
                    error = "Invalid HTML content",
                    message = "The provided HTML contains invalid or potentially dangerous content"
                });
                return;
            }

            await next();
        }
    }
}