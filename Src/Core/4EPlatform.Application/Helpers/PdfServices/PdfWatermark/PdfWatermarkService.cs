using _4EPlatform.Application.Helpers.PdfConverter;
using _4EPlatform.Application.IClientGrpc.User;
using iText.IO.Font;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using PuppeteerSharp;
using System.Net;

namespace _4EPlatform.Application.Helpers.PdfServices.PdfWatermark
{
    public class PdfWatermarkService : IPdfWatermarkService
    {
        private readonly IUserClient _userClient;
        private readonly Guid _loggedInUserId;
        private string _cachedUserName;
        private readonly PuppeteerBrowserService _browserService;

        public PdfWatermarkService(
                IUserClient userClient,
                IHttpContextAccessor httpContextAccessor,
                PuppeteerBrowserService browserService)
        {
            _userClient = userClient;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _browserService = browserService;
        }

        // ============================================================
        // ✅ watermarkStyle: اختياري - افتراضيًا Tiled (متكررة)
        //    لو عايزها واحدة كبيرة زي الأصل ابعت WatermarkStyle.Single
        //    (WatermarkStyle معرفة في _4EPlatform.Application.Helpers.PdfConverter)
        // ============================================================
        public async Task AddTextWatermark(Stream inputFile, Stream outputPdf, string fileName, WatermarkStyle watermarkStyle = WatermarkStyle.Tiled)
        {
            Stream pdfStream;

            var extension = Path.GetExtension(fileName).ToLower();

            if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
            {
                if (inputFile.CanSeek)
                    inputFile.Position = 0;
                pdfStream = ConvertImageToPdf(inputFile);
            }
            else
            {
                if (inputFile.CanSeek)
                    inputFile.Position = 0;
                pdfStream = inputFile;
            }

            // جيب النص
            var watermarkText = await GetUserName();

            var reader = new PdfReader(pdfStream);
            var writer = new PdfWriter(outputPdf);
            var pdfDocument = new PdfDocument(reader, writer);

            // الحصول على حجم الصفحة الأولى
            var firstPage = pdfDocument.GetPage(1);
            var pageSize = firstPage.GetPageSize();

            int numberOfPages = pdfDocument.GetNumberOfPages();

            switch (watermarkStyle)
            {
                case WatermarkStyle.Single:
                    await ApplySingleWatermark(pdfDocument, pageSize, watermarkText, numberOfPages);
                    break;

                case WatermarkStyle.Tiled:
                default:
                    await ApplyTiledWatermark(pdfDocument, pageSize, watermarkText, numberOfPages);
                    break;
            }

            pdfDocument.Close();
        }

        // ============================================================
        // ✅ [Single] صورة واحدة كبيرة متوسطة في منتصف كل صفحة
        // ============================================================
        private async Task ApplySingleWatermark(PdfDocument pdfDocument, iText.Kernel.Geom.Rectangle pageSize, string watermarkText, int numberOfPages)
        {
            // حساب حجم العلامة المائية (نسبة من الصفحة)
            var watermarkWidth = pageSize.GetWidth() * 0.8; // 80% من عرض الصفحة
            var watermarkHeight = pageSize.GetHeight() * 0.12; // 12% من ارتفاع الصفحة

            // حساب حجم الخط المناسب (يتناقص كلما زاد طول النص)
            var fontSize = CalculateFontSize(watermarkText, watermarkWidth);

            // عمل صورة للـ watermark
            var watermarkImageBytes = await GenerateWatermarkImageAsync(watermarkText, fontSize, (float)watermarkWidth, (float)watermarkHeight);

            var imageData = ImageDataFactory.Create(watermarkImageBytes);
            var image = new iText.Layout.Element.Image(imageData);

            for (int i = 1; i <= numberOfPages; i++)
            {
                var page = pdfDocument.GetPage(i);
                var currentPageSize = page.GetPageSize();

                var canvas = new Canvas(page, currentPageSize);

                // توسيط الصورة
                image
                    .SetOpacity(0.25f)
                    .SetRotationAngle(Math.PI / 4)
                    .SetFixedPosition(
                        i,
                        (currentPageSize.GetWidth() - (float)watermarkWidth) / 2,
                        (currentPageSize.GetHeight() - (float)watermarkHeight) / 2,
                        (float)watermarkWidth
                    );

                canvas.Add(image);
                canvas.Close();
            }
        }

        // ============================================================
        // ✅ [Tiled] صورة واحدة بحجم الصفحة كاملة، فيها النص متكرر
        //    كصفوف مايلة (الدوران باين جوه الـ pattern نفسه)
        // ============================================================
        private async Task ApplyTiledWatermark(PdfDocument pdfDocument, iText.Kernel.Geom.Rectangle pageSize, string watermarkText, int numberOfPages)
        {
            var imageCache = new Dictionary<(int w, int h), ImageData>();

            for (int i = 1; i <= numberOfPages; i++)
            {
                var page = pdfDocument.GetPage(i);
                var box = page.GetPageSize();

                var key = ((int)Math.Ceiling(box.GetWidth()), (int)Math.Ceiling(box.GetHeight()));
                if (!imageCache.TryGetValue(key, out var imageData))
                {
                    var bytes = await GenerateTiledWatermarkImageAsync(watermarkText, box.GetWidth(), box.GetHeight());
                    imageData = ImageDataFactory.Create(bytes);
                    imageCache[key] = imageData;
                }

                page.NewContentStreamBefore().GetOutputStream().WriteBytes(System.Text.Encoding.ASCII.GetBytes("q\n"));
                page.NewContentStreamAfter().GetOutputStream().WriteBytes(System.Text.Encoding.ASCII.GetBytes("\nQ\n"));

                var canvas = new PdfCanvas(page.NewContentStreamAfter(), page.GetResources(), pdfDocument);
                canvas.AddImageFittedIntoRectangle(
                    imageData,
                    new iText.Kernel.Geom.Rectangle(box.GetLeft(), box.GetBottom(), box.GetWidth(), box.GetHeight()),
                    false);
            }
        }
        private float CalculateFontSize(string text, double availableWidth)
        {
            int textLength = text.Length;

            // حجم الخط الأساسي
            if (textLength <= 10)
                return 60;

            if (textLength <= 15)
                return 50;

            if (textLength <= 20)
                return 42;

            if (textLength <= 25)
                return 36;

            if (textLength <= 30)
                return 30;

            if (textLength <= 35)
                return 26;

            if (textLength <= 40)
                return 22;

            // للأسامي الطويلة جداً
            return 18;
        }

        // ============================================================
        // ✅ [Single] Puppeteer - صورة نص واحدة في سطر واحد
        // ============================================================
        private async Task<byte[]> GenerateWatermarkImageAsync(string text, float fontSize, float width, float height)
        {
            var fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts", "Cairo-Bold.ttf");
            var fontBase64 = Convert.ToBase64String(File.ReadAllBytes(fontPath));

            // ترميز النص لتفادي مشاكل الـ HTML
            var encodedText = WebUtility.HtmlEncode(text);

            var html = $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='UTF-8'>
<style>
    @font-face {{
        font-family: 'Cairo';
        src: url('data:font/truetype;base64,{fontBase64}') format('truetype');
        font-weight: 700;
        font-display: swap;
    }}
    * {{ 
        margin: 0; 
        padding: 0; 
        box-sizing: border-box;
    }}
    body {{
        width: {width}px;
        height: {height}px;
        display: flex;
        align-items: center;
        justify-content: center;
        background: transparent;
        overflow: hidden;
    }}
    .watermark {{
        font-family: 'Cairo', Arial, sans-serif;
        font-size: {fontSize}px;
        font-weight: 700;
        color: rgb(150, 150, 150);
        white-space: nowrap; /* ✅ سطر واحد فقط - يمنع الالتفاف */
        direction: rtl;
        padding: 10px;
        max-width: {width - 20}px;
        overflow-x: auto;
        overflow-y: hidden;
        text-overflow: clip;
    }}
</style>
</head>
<body>
    <div class='watermark'>{encodedText}</div>
</body>
</html>";

            var browser = await _browserService.GetBrowserAsync();
            await using var page = await browser.NewPageAsync();

            await page.SetViewportAsync(new ViewPortOptions
            {
                Width = (int)width,
                Height = (int)height,
                DeviceScaleFactor = 2
            });

            await page.SetContentAsync(html, new NavigationOptions
            {
                WaitUntil = new[] { WaitUntilNavigation.Networkidle0 },
                Timeout = 60000
            });

            // انتظر قليلاً للتأكد من تحميل الخط
            try
            {
                await page.WaitForSelectorAsync(".watermark", new WaitForSelectorOptions { Timeout = 10000 });
                await Task.Delay(200);
            }
            catch (TimeoutException)
            {
                // استمر
            }

            var screenshot = await page.ScreenshotDataAsync(new ScreenshotOptions
            {
                Type = ScreenshotType.Png,
                OmitBackground = true
            });

            return screenshot;
        }

        // ============================================================
        // ✅ [Tiled] Puppeteer - صورة بحجم الصفحة كاملة فيها الـ pattern متكرر
        //    نفس فكرة الـ background-image + background-repeat اللي في PdfService
        // ============================================================
        private async Task<byte[]> GenerateTiledWatermarkImageAsync(string text, float pageWidthPt, float pageHeightPt)
        {
            var fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts", "Cairo-Bold.ttf");
            var fontBase64 = Convert.ToBase64String(File.ReadAllBytes(fontPath));

            var patternDataUri = BuildWatermarkPatternSvg(text);

            // نحول أبعاد الصفحة من نقاط (pt) إلى بكسل (نفس القيمة تقريبًا، 1pt ≈ 1.333px عند 96dpi)
            // هنا بنستخدمها زي ما هي عشان نحافظ على نسبة الصفحة بالظبط
            int width = (int)Math.Ceiling(pageWidthPt);
            int height = (int)Math.Ceiling(pageHeightPt);

            var html = $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='UTF-8'>
<style>
    * {{
        margin: 0;
        padding: 0;
        box-sizing: border-box;
    }}
    html, body {{
        width: {width}px;
        height: {height}px;
        background: transparent;
        overflow: hidden;
    }}
    .watermark-tile {{
        width: {width}px;
        height: {height}px;
        background-image: url('{patternDataUri}');
        background-repeat: repeat;
    }}
</style>
</head>
<body>
    <div class='watermark-tile'></div>
</body>
</html>";

            var browser = await _browserService.GetBrowserAsync();
            await using var page = await browser.NewPageAsync();

            await page.SetViewportAsync(new ViewPortOptions
            {
                Width = width,
                Height = height,
                DeviceScaleFactor = 2
            });

            await page.SetContentAsync(html, new NavigationOptions
            {
                WaitUntil = new[] { WaitUntilNavigation.Networkidle0 },
                Timeout = 60000
            });

            try
            {
                await page.WaitForSelectorAsync(".watermark-tile", new WaitForSelectorOptions { Timeout = 10000 });
                await Task.Delay(200);
            }
            catch (TimeoutException)
            {
                // استمر
            }

            var screenshot = await page.ScreenshotDataAsync(new ScreenshotOptions
            {
                Type = ScreenshotType.Png,
                OmitBackground = true
            });

            return screenshot;
        }

        // ============================================================
        // ✅ [Tiled] بناء SVG صغير (tile) فيه النص مايل - بيتكرر كخلفية
        //    حجم الخط وحجم الـ tile بيتغيروا تلقائيًا حسب طول النص
        // ============================================================
private string BuildWatermarkPatternSvg(string text)
{
    var safeText = System.Net.WebUtility.HtmlEncode(text);
    int textLength = text.Length;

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
        tileWidth = 240;
        tileHeight = 95;
    }
    else
    {
        fontSize = 9;
        tileWidth = 175;
        tileHeight = 100;
    }

    // ✅ اتقلب الاتجاه من -30 لـ +30
    //    عشان بداية الكلمة (الشمال) تبقى فوق وتميل لتحت وهي رايحة لليمين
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
        private async Task<string> GetUserName()
        {
            if (!string.IsNullOrEmpty(_cachedUserName))
                return _cachedUserName;

            var userData = await _userClient.GetUsersInfoByIds(_loggedInUserId.ToString());

            _cachedUserName =
                $"{userData.UserName ?? ""}".Trim();

            return _cachedUserName;
        }

        private byte[] ReadFully(Stream input)
        {
            using var ms = new MemoryStream();
            input.CopyTo(ms);
            return ms.ToArray();
        }

        private MemoryStream ConvertImageToPdf(Stream imageStream)
        {
            using var tempStream = new MemoryStream();

            var writer = new PdfWriter(tempStream);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            var imageData = ImageDataFactory.Create(ReadFully(imageStream));
            var image = new Image(imageData);

            image.SetAutoScale(true);

            document.Add(image);
            document.Close();

            var resultStream = new MemoryStream(tempStream.ToArray());
            resultStream.Position = 0;

            return resultStream;
        }


    }
}