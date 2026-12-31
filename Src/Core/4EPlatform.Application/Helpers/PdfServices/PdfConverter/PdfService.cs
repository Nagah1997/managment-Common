using _4EPlatform.Application.Helpers.PdfConverter;
using _4EPlatform.Application.IClientGrpc.User;
using PuppeteerSharp;
using PuppeteerSharp.Media;
using System.Net;

namespace _4EPlatform.Application.Helpers.PdfServices.PdfConverter
{
    public class PdfService
    {
        private readonly PuppeteerBrowserService _browserService;
        private readonly IUserClient _userClient;
        private readonly IHtmlSanitizerService _htmlSanitizerService;
        public Guid _loggedInUserId;

        public PdfService(
            PuppeteerBrowserService browserService,
            IUserClient userClient,
            IHttpContextAccessor httpContextAccessor,
            IHtmlSanitizerService htmlSanitizerService)
        {
            _browserService = browserService;
            _userClient = userClient;
            _htmlSanitizerService = htmlSanitizerService;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
        }
        public async Task<byte[]> ConvertHtmlToPdfAsync(string html)
        {
            // ✅ طبقة حماية إضافية: تطهير HTML مرة أخرى كـ Defense in Depth
            var sanitizedHtml = _htmlSanitizerService.Sanitize(html);

            // الحصول على المتصفح
            var browser = await _browserService.GetBrowserAsync();
            using var page = await browser.NewPageAsync();

            // ✅ اعتراض الطلبات الخطيرة داخل المتصفح
            await page.SetRequestInterceptionAsync(true);

            page.Request += (sender, e) =>
            {
                var requestUrl = e.Request.Url.ToLower();

                // منع الوصول للملفات المحلية
                if (requestUrl.StartsWith("file://") ||
                    requestUrl.StartsWith("javascript:") ||
                    requestUrl.StartsWith("data:") ||
                    requestUrl.StartsWith("vbscript:") ||
                    requestUrl.StartsWith("ftp:"))
                {
                    e.Request.AbortAsync();
                    return;
                }

                // منع الوصول لـ cloud metadata endpoints
                if (requestUrl.Contains("169.254.169.254") ||   // AWS IMDS
                    requestUrl.Contains("metadata.google.internal") || // GCP
                    requestUrl.Contains("169.254.0.2"))  // Azure IMDS
                {
                    e.Request.AbortAsync();
                    return;
                }

                // السماح فقط بـ HTTP و HTTPS
                if (!requestUrl.StartsWith("http://") && !requestUrl.StartsWith("https://"))
                {
                    e.Request.AbortAsync();
                    return;
                }

                e.Request.ContinueAsync();
            };

            // إضافة العلامة المائية
            var htmlWithWatermark = InjectWatermark(sanitizedHtml);

            // تحميل المحتوى في المتصفح
            await page.SetContentAsync(
                htmlWithWatermark,
                new NavigationOptions
                {
                    WaitUntil = new[] { WaitUntilNavigation.Networkidle0 },
                    Timeout = 30000
                }
            );

            // تحويل إلى PDF
            return await page.PdfDataAsync(new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true
            });
        }
        private string InjectWatermark(string html)
        {
            string watermarkText;
            var userData = _userClient.GetUsersInfoByIds(_loggedInUserId.ToString()).Result;
            watermarkText = $"{userData.FirstName ?? ""} {userData.SecondName ?? ""} {userData.ThirdName ?? ""} {userData.FourthName ?? ""}";

            return html.Replace(
                "</body>",
                $@"
                <style>
                .watermark {{
                    position: fixed;
                    top: 50%;
                    left: 50%;
                    transform: translate(-50%, -50%) rotate(-45deg);
                    font-size: 80px;
                    color: rgba(150,150,150,0.2);
                    z-index: 9999;
                    pointer-events: none;
                    white-space: nowrap;
                }}
                </style>
                <div class='watermark'>{WebUtility.HtmlEncode(watermarkText)}</div>
                </body>"
                            );
        }


    }
}
