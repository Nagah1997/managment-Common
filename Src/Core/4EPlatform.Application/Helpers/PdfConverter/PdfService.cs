using _4EPlatform.Application.Helpers.PdfServices;
using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Application.PdfTemplates;
using iTextSharp.text.pdf;
using Microsoft.Extensions.Logging;
using PuppeteerSharp;
using PuppeteerSharp.Media;
using System.Net;
using System.Text.RegularExpressions;

namespace _4EPlatform.Application.Helpers.PdfConverter
{
    // ============================================================
    // ✅ نوع العلامة المائية: واحدة كبيرة في المنتصف أو متكررة (صفوف)
    // ============================================================
    public enum WatermarkStyle
    {
        Single,
        Tiled
    }

    public class PdfService
    {
        private readonly PuppeteerBrowserService _browserService;
        private readonly IUserClient _userClient;
        private readonly IHtmlSanitizerService _htmlSanitizerService;
        private readonly ILogger<PdfService> _logger;
        public Guid _loggedInUserId;
        private readonly PdfHeaderFooterTemplates _pdfTemplates;
        private const bool USE_PDF_MARGINS = true;
        private const int HEADER_H = 90;
        private const int FOOTER_H = 70;

        // ✅ الجديد: margin علوي/سفلي للنسخة العادية (من غير header/footer)
        //    من غيره البوردر هيتقفل بس هيلزق في حرف الصفحة ومش هيبان
        private const int PLAIN_MARGIN_PX = 24;

        private static string? _fontRegularBase64;
        private static string? _fontMediumBase64;
        private static string? _fontSemiBoldBase64;
        private static string? _fontBoldBase64;
        private static string? _fontLightBase64;
        private static readonly object _fontLock = new object();

        public PdfService(
            PuppeteerBrowserService browserService,
            IUserClient userClient,
            IHttpContextAccessor httpContextAccessor,
            IHtmlSanitizerService htmlSanitizerService,
            ILogger<PdfService> logger,
            PdfHeaderFooterTemplates pdfTemplates)
        {
            _browserService = browserService;
            _userClient = userClient;
            _htmlSanitizerService = htmlSanitizerService;
            _logger = logger;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _logger.LogInformation("[PdfService] Initialized for user: {UserId}", _loggedInUserId);
            _pdfTemplates = pdfTemplates;
        }

        // ============================================================
        // ✅ watermarkStyle: اختياري - افتراضيًا Tiled (متكررة)
        //    لو عايزها واحدة كبيرة زي الأول ابعت WatermarkStyle.Single
        // ============================================================
        public async Task<byte[]> ConvertHtmlToPdfAsync(string html, bool? isWatermark, WatermarkStyle watermarkStyle = WatermarkStyle.Tiled)
        {
            _logger.LogInformation("[PdfService] ConvertHtmlToPdfAsync started - HTML length: {Length}", html?.Length ?? 0);

            try
            {
                // Step 1
                _logger.LogInformation("[PdfService] Step 1: EnsureCharset");
                var step1 = EnsureCharset(html);
                _logger.LogInformation("[PdfService] Step 1 done - length: {Length}", step1.Length);

                // Step 2
                _logger.LogInformation("[PdfService] Step 2: RemoveExternalFontLinks");
                var step2 = RemoveExternalFontLinks(step1);
                _logger.LogInformation("[PdfService] Step 2 done - length: {Length}", step2.Length);

                // Step 3
                _logger.LogInformation("[PdfService] Step 3: InjectCairoFont");
                var step3 = InjectCairoFont(step2);
                _logger.LogInformation("[PdfService] Step 3 done - length: {Length}", step3.Length);

                // Step 4 - ✅ Always assign step4 from step3 first
                string step4 = step3;

                if (isWatermark == true)
                {
                    _logger.LogInformation("[PdfService] Step 4: InjectWatermark - Style: {Style}", watermarkStyle);
                    step4 = await InjectWatermarkAsync(step3, watermarkStyle);
                    _logger.LogInformation("[PdfService] Step 4 done - length: {Length}", step4.Length);
                }
                else
                {
                    _logger.LogInformation("[PdfService] Step 4: Skipping watermark - using step3 as final HTML");
                }

                // Step 5
                _logger.LogInformation("[PdfService] Step 5: GetBrowser");
                var browser = await _browserService.GetBrowserAsync();
                _logger.LogInformation("[PdfService] Step 5 done - browser obtained");

                // Step 6
                _logger.LogInformation("[PdfService] Step 6: NewPage");
                using var page = await browser.NewPageAsync();
                _logger.LogInformation("[PdfService] Step 6 done - new page created");

                // Step 7
                _logger.LogInformation("[PdfService] Step 7: SetContentAsync");
                await page.SetContentAsync(
                    step4,
                    new NavigationOptions
                    {
                        WaitUntil = new[] { WaitUntilNavigation.DOMContentLoaded },
                        Timeout = 60000
                    }
                );
                _logger.LogInformation("[PdfService] Step 7 done - content set");

                // Step 8
                _logger.LogInformation("[PdfService] Step 8: PdfDataAsync");
                var pdfBytes = await page.PdfDataAsync(new PdfOptions
                {
                    Format = PaperFormat.A4,
                    PrintBackground = true
                });
                _logger.LogInformation("[PdfService] Step 8 done - PDF size: {Size} bytes", pdfBytes.Length);

                return pdfBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[PdfService] ConvertHtmlToPdfAsync FAILED at unknown step");
                throw;
            }
        }

        // ============================================================
        // ✅ الجديد: نفس ConvertHtmlToPdfAsync (من غير header/footer)
        //    بس البوردر بيتقفل في آخر الصفحة ويتفتح من جديد في اللي بعدها
        // ============================================================
        public async Task<byte[]> ConvertHtmlToPdfWithBorderSplitAsync(
            string html, bool? isWatermark, WatermarkStyle watermarkStyle = WatermarkStyle.Tiled)
        {
            _logger.LogInformation("[PdfService] ConvertHtmlToPdfWithBorderSplitAsync started - HTML length: {Length}", html?.Length ?? 0);

            try
            {
                var step1 = EnsureCharset(html);
                var step2 = RemoveExternalFontLinks(step1);
                var step3 = InjectCairoFont(step2);

                string step4 = step3;
                if (isWatermark == true)
                {
                    step4 = await InjectWatermarkAsync(step3, watermarkStyle);
                }

                var browser = await _browserService.GetBrowserAsync();
                using var page = await browser.NewPageAsync();

                await page.SetContentAsync(
                    step4,
                    new NavigationOptions
                    {
                        WaitUntil = new[] { WaitUntilNavigation.DOMContentLoaded },
                        Timeout = 60000
                    });

                await ApplyBorderSplitOnlyAsync(page, PLAIN_MARGIN_PX, PLAIN_MARGIN_PX);

                var pdfBytes = await page.PdfDataAsync(new PdfOptions
                {
                    Format = PaperFormat.A4,
                    PrintBackground = true,
                    PreferCSSPageSize = false,
                    MarginOptions = new MarginOptions
                    {
                        Top = $"{PLAIN_MARGIN_PX}px",
                        Bottom = $"{PLAIN_MARGIN_PX}px",
                        Left = "0px",
                        Right = "0px"
                    }
                });

                _logger.LogInformation("[PdfService] PDF size: {Size} bytes", pdfBytes.Length);
                return pdfBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[PdfService] ConvertHtmlToPdfWithBorderSplitAsync FAILED");
                throw;
            }
        }

        // ============================================================
        // ✅ الجديد: helper خاص بالنسخة اللي فوق بس
        //    - يحوّل table.layout لـ block عشان الكارت يتقسم بين الصفحات
        //    - يحط box-decoration-break: clone على أي عنصر ليه برودر كامل
        //    (مفيش viewport ولا spacers ولا thead/tfoot لأن مفيش header/footer)
        // ============================================================
        private async Task ApplyBorderSplitOnlyAsync(IPage page, int topPx, int bottomPx)
        {
            await page.EmulateMediaTypeAsync(MediaType.Print);

            await page.AddStyleTagAsync(new AddTagOptions
            {
                Content = $@"
            @page {{
                size: A4;
                margin: {topPx}px 0 {bottomPx}px 0 !important;
            }}
            @media print {{
                html, body {{ height: auto !important; overflow: visible !important; }}
                table.layout, table.layout > tbody, table.layout > tbody > tr,
                table.layout > tbody > tr > td {{ display: block !important; width: 100% !important; }}
            }}"
            });

            var bordered = await page.EvaluateFunctionAsync<int>(@"() => {
        let n = 0;
        for (const el of document.body.querySelectorAll('*')) {
            const cs = getComputedStyle(el);
            if (/^table|^inline$/.test(cs.display)) continue;

            const ok = ['Top','Right','Bottom','Left'].every(s =>
                parseFloat(cs['border' + s + 'Width']) > 0 &&
                cs['border' + s + 'Style'] !== 'none');
            if (!ok) continue;

            el.style.setProperty('box-decoration-break', 'clone');
            el.style.setProperty('-webkit-box-decoration-break', 'clone');
            n++;
        }
        return n;
    }");

            _logger.LogInformation("[PdfService] Bordered elements cloned: {Count}", bordered);
        }





        public async Task<byte[]> ConvertHtmlToPdfWithHeaderAndFooterAsync(
            string html, bool? isWatermark, CardType cardType, WatermarkStyle watermarkStyle = WatermarkStyle.Tiled)
        {
            _logger.LogInformation("[PdfService] ConvertHtmlToPdfWithHeaderAndFooterAsync started - HTML length: {Length}", html?.Length ?? 0);

            try
            {
                var step1 = EnsureCharset(html);
                var step2 = RemoveExternalFontLinks(step1);
                var step3 = InjectCairoFont(step2);

                string step4 = step3;
                if (isWatermark == true)
                {
                    step4 = await InjectWatermarkAsync(step3, watermarkStyle);
                }

                var browser = await _browserService.GetBrowserAsync();
                using var page = await browser.NewPageAsync();

                await page.SetContentAsync(
                    step4,
                    new NavigationOptions
                    {
                        WaitUntil = new[] { WaitUntilNavigation.DOMContentLoaded },
                        Timeout = 60000
                    });

                await ApplyPageDesignAsync(page);

                var pdfBytes = await page.PdfDataAsync(new PdfOptions
                {
                    Format = PaperFormat.A4,
                    PrintBackground = true,
                    PreferCSSPageSize = false,
                    DisplayHeaderFooter = true,
                    HeaderTemplate = _pdfTemplates.GetHeader("55"),
                    FooterTemplate = _pdfTemplates.GetFooter(cardType, DateTime.Now),
                    MarginOptions = new MarginOptions
                    {
                        Top = PdfHeaderFooterTemplates.TopMargin,
                        Bottom = PdfHeaderFooterTemplates.BottomMargin,
                        Left = "0px",
                        Right = "0px"
                    }
                });

                _logger.LogInformation("[PdfService] PDF size: {Size} bytes", pdfBytes.Length);
                return pdfBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[PdfService] ConvertHtmlToPdfWithHeaderAndFooterAsync FAILED");
                throw;
            }
        }

        private async Task ApplyPageDesignAsync(IPage page)
        {
            await page.EmulateMediaTypeAsync(MediaType.Print);

            double contentHeight = 1122.5
                - PdfHeaderFooterTemplates.TopMarginPx
                - PdfHeaderFooterTemplates.BottomMarginPx;

            await page.SetViewportAsync(new ViewPortOptions
            {
                Width = 794,
                Height = (int)Math.Floor(contentHeight)
            });

            // - @page: نكتب الـ margins هنا عشان تغلب @page { margin: 0 } اللي في الـ HTML
            // - نصفّر الـ spacers، ونحوّل الجدول لـ block عشان الكارت يتقسم بين الصفحات
            await page.AddStyleTagAsync(new AddTagOptions
            {
                Content = $@"
            @page {{
                size: A4;
                margin: {PdfHeaderFooterTemplates.TopMarginPx}px 0 {PdfHeaderFooterTemplates.BottomMarginPx}px 0 !important;
            }}
            :root {{ --header-h: 0px !important; --footer-h: 0px !important; }}
            .spacer-top, .spacer-bottom {{ height: 0 !important; }}
            @media print {{
                html, body {{ height: auto !important; overflow: visible !important; }}
                table.layout, table.layout > tbody, table.layout > tbody > tr,
                table.layout > tbody > tr > td {{ display: block !important; width: 100% !important; }}
                table.layout > thead, table.layout > tfoot {{ display: none !important; }}

                .main h1 {{ font-size: 22px !important; }}
                .main h2 {{ font-size: 17px !important; line-height: 1.6 !important; }}
                .main h3 {{ font-size: 14px !important; }}
                .main h4 {{ font-size: 12px !important; }}
                .main p, .main li {{ font-size: 15px !important; line-height: 26px !important; }}
                .main > div {{ padding: 12px !important; margin-top: 20px !important; }}
            }}"
            });

            // box-decoration-break: clone على كل عنصر عليه برودر كامل
            var bordered = await page.EvaluateFunctionAsync<int>(@"() => {
        let n = 0;
        for (const el of document.body.querySelectorAll('*')) {
            const cs = getComputedStyle(el);
            if (/^table|^inline$/.test(cs.display)) continue;

            const ok = ['Top','Right','Bottom','Left'].every(s =>
                parseFloat(cs['border' + s + 'Width']) > 0 &&
                cs['border' + s + 'Style'] !== 'none');
            if (!ok) continue;

            el.style.setProperty('box-decoration-break', 'clone');
            el.style.setProperty('-webkit-box-decoration-break', 'clone');
            n++;
        }
        return n;
    }");

            _logger.LogInformation("[PdfService] Bordered elements cloned: {Count}", bordered);
        }
        // ============================================================
        private string EnsureCharset(string html)
        {
            _logger.LogDebug("[PdfService][EnsureCharset] Checking charset");

            if (!html.Contains("charset", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("[PdfService][EnsureCharset] No charset found - injecting UTF-8");

                if (html.Contains("<head>", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogDebug("[PdfService][EnsureCharset] Injected after <head>");
                    return Regex.Replace(html, "<head>", "<head><meta charset='UTF-8'>", RegexOptions.IgnoreCase);
                }

                if (html.Contains("<html", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogDebug("[PdfService][EnsureCharset] Injected new <head> after <html>");
                    var idx = html.IndexOf('>', html.IndexOf("<html", StringComparison.OrdinalIgnoreCase)) + 1;
                    return html.Insert(idx, "<head><meta charset='UTF-8'></head>");
                }

                _logger.LogDebug("[PdfService][EnsureCharset] Prepended charset meta tag");
                return "<meta charset='UTF-8'>" + html;
            }

            _logger.LogDebug("[PdfService][EnsureCharset] Charset already exists - skipped");
            return html;
        }

        // ============================================================
        // ✅ شيل Google Fonts بس
        // ============================================================
        private string RemoveExternalFontLinks(string html)
        {
            _logger.LogDebug("[PdfService][RemoveExternalFontLinks] Removing external font links");

            var before = html.Length;

            html = Regex.Replace(
                html,
                @"<link[^>]*(fonts\.googleapis\.com|fonts\.gstatic\.com|use\.typekit\.net|use\.fontawesome\.com)[^>]*/?>",
                "",
                RegexOptions.IgnoreCase
            );

            html = Regex.Replace(
                html,
                @"@import\s+url\s*\(\s*['""]?https?://fonts\.[^)]+['""]?\s*\)\s*;?",
                "",
                RegexOptions.IgnoreCase
            );

            _logger.LogInformation("[PdfService][RemoveExternalFontLinks] Done - removed {Count} chars", before - html.Length);
            return html;
        }

        // ============================================================
        // ✅ حقن Cairo بكل الـ weights كـ base64
        // ============================================================
        private string InjectCairoFont(string html)
        {
            _logger.LogDebug("[PdfService][InjectCairoFont] Starting font injection");

            try
            {
                LoadAllFonts();

                var fontStyle = $@"
<style id='cairo-injection'>
    @font-face {{
        font-family: 'Cairo';
        src: url('data:font/truetype;base64,{_fontLightBase64}') format('truetype');
        font-weight: 100;
        font-style: normal;
        font-display: block;
    }}
    @font-face {{
        font-family: 'Cairo';
        src: url('data:font/truetype;base64,{_fontRegularBase64}') format('truetype');
        font-weight: 200;
        font-style: normal;
        font-display: block;
    }}
    @font-face {{
        font-family: 'Cairo';
        src: url('data:font/truetype;base64,{_fontMediumBase64}') format('truetype');
        font-weight: 300;
        font-style: normal;
        font-display: block;
    }}
    @font-face {{
        font-family: 'Cairo';
        src: url('data:font/truetype;base64,{_fontSemiBoldBase64}') format('truetype');
        font-weight: 400;
        font-style: normal;
        font-display: block;
    }}
    @font-face {{
        font-family: 'Cairo';
        src: url('data:font/truetype;base64,{_fontBoldBase64}') format('truetype');
        font-weight: 500;
        font-style: normal;
        font-display: block;
    }}
    * {{
        font-family: 'Cairo', Arial, sans-serif !important;
    }}
</style>";

                if (html.Contains("<head>", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogDebug("[PdfService][InjectCairoFont] Injected after <head>");
                    return Regex.Replace(html, "<head>", "<head>" + fontStyle, RegexOptions.IgnoreCase);
                }

                if (html.Contains("</head>", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogDebug("[PdfService][InjectCairoFont] Injected before </head>");
                    return Regex.Replace(html, "</head>", fontStyle + "</head>", RegexOptions.IgnoreCase);
                }

                _logger.LogWarning("[PdfService][InjectCairoFont] No <head> found - prepended font style");
                return fontStyle + html;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[PdfService][InjectCairoFont] FAILED to inject Cairo font");
                return html;
            }
        }

        // ============================================================
        // ✅ تحميل الـ fonts من الـ disk مع cache
        // ============================================================
        private void LoadAllFonts()
        {
            if (_fontRegularBase64 != null)
            {
                _logger.LogDebug("[PdfService][LoadAllFonts] Fonts already cached - skipping");
                return;
            }

            lock (_fontLock)
            {
                if (_fontRegularBase64 != null) return;

                var fontsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts");
                _logger.LogInformation("[PdfService][LoadAllFonts] Loading fonts from: {FontsDir}", fontsDir);

                if (!Directory.Exists(fontsDir))
                {
                    _logger.LogError("[PdfService][LoadAllFonts] Fonts directory NOT FOUND: {FontsDir}", fontsDir);
                    throw new DirectoryNotFoundException($"Fonts directory not found: {fontsDir}");
                }

                _fontRegularBase64 = LoadFont(Path.Combine(fontsDir, "Cairo-Regular.ttf"));
                _fontMediumBase64 = LoadFont(Path.Combine(fontsDir, "Cairo-Medium.ttf"));
                _fontSemiBoldBase64 = LoadFont(Path.Combine(fontsDir, "Cairo-SemiBold.ttf"));
                _fontBoldBase64 = LoadFont(Path.Combine(fontsDir, "Cairo-Bold.ttf"));
                _fontLightBase64 = LoadFont(Path.Combine(fontsDir, "Cairo-Light.ttf"));

                _logger.LogInformation("[PdfService][LoadAllFonts] All Cairo fonts loaded and cached successfully");
            }
        }

        private string LoadFont(string path)
        {
            _logger.LogDebug("[PdfService][LoadFont] Loading: {Path}", path);

            if (!File.Exists(path))
            {
                _logger.LogError("[PdfService][LoadFont] Font file NOT FOUND: {Path}", path);
                throw new FileNotFoundException($"Font not found: {path}");
            }

            var bytes = File.ReadAllBytes(path);
            _logger.LogDebug("[PdfService][LoadFont] Loaded {Size} bytes from {Path}", bytes.Length, path);
            return Convert.ToBase64String(bytes);
        }

        // ============================================================
        // ✅ العلامة المائية الديناميكية - بتوجه حسب الـ style المطلوب
        // ============================================================
        private async Task<string> InjectWatermarkAsync(string html, WatermarkStyle watermarkStyle)
        {
            _logger.LogDebug("[PdfService][InjectWatermark] Fetching user data for watermark - UserId: {UserId}", _loggedInUserId);

            try
            {
                var userData = await _userClient.GetUsersInfoByIds(_loggedInUserId.ToString());

                if (userData == null)
                {
                    _logger.LogWarning("[PdfService][InjectWatermark] User data is null - using Confidential");
                    return ReplaceBodyWithDynamicWatermark(html, "Confidential", watermarkStyle);
                }

                var watermarkText = $"{userData.UserName}".Trim();

                if (string.IsNullOrWhiteSpace(watermarkText))
                {
                    _logger.LogWarning("[PdfService][InjectWatermark] Watermark text is empty - using Confidential");
                    watermarkText = "Confidential";
                }

                _logger.LogInformation("[PdfService][InjectWatermark] Watermark text: '{WatermarkText}' (Length: {Length})", watermarkText, watermarkText.Length);

                return ReplaceBodyWithDynamicWatermark(html, watermarkText, watermarkStyle);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[PdfService][InjectWatermark] FAILED to get user data - using Confidential");
                return ReplaceBodyWithDynamicWatermark(html, "Confidential", watermarkStyle);
            }
        }

        // ============================================================
        // ✅ استبدال الـ body بالعلامة المائية - بيختار الطريقة حسب الـ Switch
        // ============================================================
        private string ReplaceBodyWithDynamicWatermark(string html, string watermarkText, WatermarkStyle watermarkStyle)
        {
            switch (watermarkStyle)
            {
                case WatermarkStyle.Single:
                    return ReplaceBodyWithSingleWatermark(html, watermarkText);

                case WatermarkStyle.Tiled:
                default:
                    return ReplaceBodyWithTiledWatermark(html, watermarkText);
            }
        }

        // ============================================================
        // ✅ [Single] العلامة المائية كنص واحد كبير في منتصف الصفحة
        // ============================================================
        private string ReplaceBodyWithSingleWatermark(string html, string watermarkText)
        {
            var fontSize = CalculateSingleFontSize(watermarkText);
            var (displayText, linesCount, lineHeight) = PrepareTextForSingleWatermark(watermarkText);
            var watermarkStyle = GetSingleWatermarkStyle(fontSize, linesCount, lineHeight);

            var watermarkBlock = $@"
{watermarkStyle}
<div class='pdf-watermark'>{displayText}</div>
</body>";

            if (html.Contains("</body>", StringComparison.OrdinalIgnoreCase))
            {
                return Regex.Replace(html, "</body>", watermarkBlock, RegexOptions.IgnoreCase);
            }

            return html + watermarkBlock;
        }

        // ============================================================
        // ✅ [Single] حساب حجم الخط بناءً على طول النص
        // ============================================================
        private float CalculateSingleFontSize(string text)
        {
            int textLength = text.Length;

            if (textLength <= 10)
                return 80;

            if (textLength <= 15)
                return 70;

            if (textLength <= 20)
                return 60;

            if (textLength <= 25)
                return 52;

            if (textLength <= 30)
                return 45;

            if (textLength <= 35)
                return 38;

            if (textLength <= 40)
                return 32;

            if (textLength <= 45)
                return 28;

            if (textLength <= 50)
                return 24;

            return 20;
        }

        // ============================================================
        // ✅ [Single] تحضير النص (تقسيم إذا كان طويلاً)
        // ============================================================
        private (string text, int linesCount, float lineHeight) PrepareTextForSingleWatermark(string originalText)
        {
            // إذا كان النص قصيراً (أقل من 25 حرف)
            if (originalText.Length <= 25)
                return (originalText, 1, 1.2f);

            // إذا كان النص طويلاً، حاول تقسيمه عند المسافات
            var words = originalText.Split(' ');

            if (words.Length > 1)
            {
                // تقسيم إلى سطرين
                int midPoint = words.Length / 2;
                string firstLine = string.Join(" ", words.Take(midPoint));
                string secondLine = string.Join(" ", words.Skip(midPoint));

                // إذا كان السطر الثاني طويلاً جداً، قلل حجم الخط أكثر
                if (secondLine.Length > 30)
                {
                    return ($"{firstLine}<br/>{secondLine}", 2, 1.4f);
                }

                return ($"{firstLine}<br/>{secondLine}", 2, 1.3f);
            }

            // إذا كان النص بدون مسافات، قسمه في المنتصف
            if (originalText.Length > 30)
            {
                int splitPoint = originalText.Length / 2;
                string firstLine = originalText.Substring(0, splitPoint);
                string secondLine = originalText.Substring(splitPoint);
                return ($"{firstLine}<br/>{secondLine}", 2, 1.3f);
            }

            // للنصوص الطويلة لكنها غير مقسمة
            if (originalText.Length > 35)
            {
                return (originalText, 1, 1.1f);
            }

            return (originalText, 1, 1.2f);
        }

        // ============================================================
        // ✅ [Single] CSS للعلامة المائية الواحدة الكبيرة
        // ============================================================
        private string GetSingleWatermarkStyle(float fontSize, int linesCount, float lineHeight)
        {
            return $@"
<style>
    .pdf-watermark {{
        position: fixed;
        top: 50%;
        left: 50%;
        transform: translate(-50%, -50%) rotate(-45deg);
        font-size: {fontSize}px;
        font-weight: 700;
        color: rgba(150, 150, 150, 0.2);
        z-index: 9999;
        pointer-events: none;
        white-space: {(linesCount > 1 ? "normal" : "nowrap")};
        text-align: center;
        line-height: {lineHeight};
        direction: rtl;
        font-family: 'Cairo', Arial, sans-serif !important;
        letter-spacing: 1px;
        text-shadow: 1px 1px 1px rgba(0,0,0,0.05);
        max-width: 90vw;
        word-wrap: break-word;
        padding: 20px;
    }}

    @media print {{
        .pdf-watermark {{
            position: fixed;
            -webkit-print-color-adjust: exact;
            print-color-adjust: exact;
        }}
    }}
</style>";
        }

        // ============================================================
        // ✅ [Tiled] العلامة المائية متكررة على شكل صفوف تغطي الصفحة
        // ============================================================
        private string ReplaceBodyWithTiledWatermark(string html, string watermarkText)
        {
            var patternDataUri = BuildWatermarkPatternSvg(watermarkText);
            var watermarkStyle = GetTiledWatermarkStyle(patternDataUri);

            var watermarkBlock = $@"
{watermarkStyle}
<div class='pdf-watermark'></div>
</body>";

            if (html.Contains("</body>", StringComparison.OrdinalIgnoreCase))
            {
                return Regex.Replace(html, "</body>", watermarkBlock, RegexOptions.IgnoreCase);
            }

            return html + watermarkBlock;
        }

        // ============================================================
        // ✅ [Tiled] بناء SVG صغير (tile) فيه النص مايل - بيتكرر كخلفية
        //    اتظبطت القيم عشان تطابق استايل الـ watermark بتاع ديوان المظالم
        //    (زاوية ميل أخف + كثافة أعلى + فونت لاتيني)
        // ============================================================
        private string BuildWatermarkPatternSvg(string text)
        {
            var safeText = System.Net.WebUtility.HtmlEncode(text);
            int textLength = text.Length;

            // ✅ حجم الـ tile أصغر بكتير من قبل عشان يديك كثافة تكرار عالية
            //    زي اللي شايفه في نموذج ديوان المظالم
            int fontSize;
            int tileWidth;
            int tileHeight;

            if (textLength <= 10)
            {
                fontSize = 13;
                tileWidth = 100;
                tileHeight = 80;
            }
            else if (textLength <= 20)
            {
                fontSize = 12;
                tileWidth = 125;
                tileHeight = 85;
            }
            else if (textLength <= 30)
            {
                fontSize = 11;
                tileWidth = 150;
                tileHeight = 90;
            }
            else if (textLength <= 40)
            {
                fontSize = 10;
                tileWidth = 175;
                tileHeight = 95;
            }
            else
            {
                fontSize = 9;
                tileWidth = 200;
                tileHeight = 100;
            }

            // ✅ زاوية الميل اتقللت من -45 لـ -30 عشان تطابق النموذج الأصلي
            var svg = $@"<svg xmlns='http://www.w3.org/2000/svg' width='{tileWidth}' height='{tileHeight}'>
    <text x='50%' y='50%'
          font-size='{fontSize}'
          font-family='Arial, Helvetica, sans-serif'
          font-weight='500'
          fill='rgba(150,150,150,0.70)'
          text-anchor='middle'
          dominant-baseline='middle'
          transform='rotate(30 {tileWidth / 2} {tileHeight / 2})'>
        {safeText}
    </text>
</svg>";

            var bytes = System.Text.Encoding.UTF8.GetBytes(svg);
            var base64 = Convert.ToBase64String(bytes);
            return $"data:image/svg+xml;base64,{base64}";
        }

        // ============================================================
        // ✅ [Tiled] CSS للعلامة المائية المتكررة (تغطي كل الصفحة بصفوف)
        // ============================================================
        private string GetTiledWatermarkStyle(string patternDataUri, int topPx = 0, int bottomPx = 0)
        {
            // A4 @96dpi = 794 x 1123 px
            return $@"
<style>
    .pdf-watermark {{
        position: fixed;
        top: -{topPx}px;
        left: 0;
        width: 794px;
        height: 1123px;
        background-image: url('{patternDataUri}');
        background-repeat: repeat;
        background-position: 0 0;
        z-index: 9999;
        pointer-events: none;
    }}

    @media print {{
        .pdf-watermark {{
            position: fixed;
            -webkit-print-color-adjust: exact;
            print-color-adjust: exact;
        }}
    }}
</style>";
        }
    }
}