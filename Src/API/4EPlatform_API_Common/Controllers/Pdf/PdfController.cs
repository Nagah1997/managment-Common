using _4EPlatform.Application.Helpers.PdfConverter;
using _4EPlatform.Application.Helpers.PdfServices.PdfWatermark;
using _4EPlatform.Application.Helpers.UploadHelper;
using _4EPlatform_API_Common.Attributes;
using _4EPlatform_Common_API.Controllers;
using System.Security;

namespace _4EPlatform_API_Common.Controllers.Pdf
{

    public class PdfController(
        PdfService _pdfService,
        IPdfWatermarkService _pdfWatermarkService,
        UrlHelperService _urlHelperService,
        IHttpClientFactory _httpClientFactory,
        IStringLocalizer<SharedResource> _sharedLocalizer) : BaseController
    {
        /// <summary>
        /// Converts HTML content to a PDF document with a tiled watermark and returns the result as a base64-encoded
        /// PDF in a JSON response.
        /// </summary>
        /// <param name="request">The request containing the HTML content and options for PDF generation.</param>
        /// <returns>A JSON object containing the content type and the base64-encoded PDF.</returns>
        [HttpPost("ConvertHtmlToPdf")]
        [RequireHtmlSanitization]
        public async Task<IActionResult> HtmlToPdf([FromBody] PdfRequest request)
        {
            try
            {
                var pdf = await _pdfService.ConvertHtmlToPdfWithHeaderAndFooterAsync(request.Html, true, request.CardType, WatermarkStyle.Tiled);
                Console.WriteLine("Start Convert base64");
                var base64 = Convert.ToBase64String(pdf);
                Console.WriteLine("End Convert base64");
                return Ok(new
                {
                    contentType = "application/pdf",
                    base64
                });
            }
            catch (SecurityException ex)
            {

                // إرجاع الـ JSON اللي عملناه في الـ Exception

                var errorDetails = System.Text.Json.JsonSerializer
                    .Deserialize<object>(ex.Message);

                return StatusCode(422, errorDetails);
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    message = "AnErrorOccurredPleaseContactSystemAdministrator"
                });
            }
        }


        /// <summary>
        /// Converts HTML content to a PDF document without applying a watermark.
        /// </summary>
        /// <param name="request">The PDF request containing the HTML content to convert.</param>
        /// <returns>A JSON object containing the content type and the base64-encoded PDF.</returns>
        [HttpPost("ConvertHtmlToPdfWithoutWatermark")]
        [RequireHtmlSanitization]
        public async Task<IActionResult> ConvertHtmlToPdfWithoutWatermark([FromBody] PdfRequest request)
        {
            try
            {
                var pdf = await _pdfService.ConvertHtmlToPdfWithHeaderAndFooterAsync(request.Html, request.IsWatermark,request.CardType, WatermarkStyle.Tiled);
                Console.WriteLine("Start Convert base64");
                var base64 = Convert.ToBase64String(pdf);
                Console.WriteLine("End Convert base64");
                return Ok(new
                {
                    contentType = "application/pdf",
                    base64
                });
            }
            catch (SecurityException ex)
            {

                // إرجاع الـ JSON اللي عملناه في الـ Exception

                var errorDetails = System.Text.Json.JsonSerializer
                    .Deserialize<object>(ex.Message);

                return StatusCode(422, errorDetails);
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    message = "AnErrorOccurredPleaseContactSystemAdministrator"
                });
            }
        }

        /// <summary>
        /// Converts HTML content to a PDF document with header and footer, applying optional watermark styling.
        /// </summary>
        /// <param name="request">The PDF request containing the HTML content and conversion options.</param>
        /// <returns>A JSON object containing the content type and the base64-encoded PDF.</returns>
        [HttpPost("GeneralConvertHtmlToPdf")]
        [RequireHtmlSanitization]
        public async Task<IActionResult> GeneralConvertHtmlToPdf([FromBody] PdfRequest request)
        {
            try
            {
                var pdf = await _pdfService.ConvertHtmlToPdfWithHeaderAndFooterAsync(request.Html, request.IsWatermark, request.CardType, WatermarkStyle.Tiled);
                Console.WriteLine("Start Convert base64");
                var base64 = Convert.ToBase64String(pdf);
                Console.WriteLine("End Convert base64");
                return Ok(new
                {
                    contentType = "application/pdf",
                    base64
                });
            }
            catch (SecurityException ex)
            {

                // إرجاع الـ JSON اللي عملناه في الـ Exception

                var errorDetails = System.Text.Json.JsonSerializer
                    .Deserialize<object>(ex.Message);

                return StatusCode(422, errorDetails);
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    message = "AnErrorOccurredPleaseContactSystemAdministrator"
                });
            }
        }

        /// <summary>
        /// Converts HTML content to a PDF document for an external sharer with header, footer, and enforced watermark.
        /// </summary>
        /// <param name="request">The PDF request containing the HTML content and conversion options.</param>
        /// <returns>A JSON object containing the content type and the base64-encoded PDF.</returns>
        [HttpPost("ConvertHtmlToPdfByExternalSharer")]
        [RequireHtmlSanitization]
        public async Task<IActionResult> ConvertHtmlToPdfByExternalSharer([FromBody] PdfRequest request)
        {
            try
            {
                var pdf = await _pdfService.ConvertHtmlToPdfWithHeaderAndFooterAsync(request.Html, true, request.CardType, WatermarkStyle.Tiled);
                Console.WriteLine("Start Convert base64");
                var base64 = Convert.ToBase64String(pdf);
                Console.WriteLine("End Convert base64");
                return Ok(new
                {
                    contentType = "application/pdf",
                    base64
                });
            }
            catch (SecurityException ex)
            {

                // إرجاع الـ JSON اللي عملناه في الـ Exception

                var errorDetails = System.Text.Json.JsonSerializer
                    .Deserialize<object>(ex.Message);

                return StatusCode(422, errorDetails);
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    message = "AnErrorOccurredPleaseContactSystemAdministrator"
                });
            }
        }


        /// <summary>
        /// Converts HTML content to a PDF document without applying a watermark for judgment scenarios.
        /// </summary>
        /// <param name="request">The PDF request containing the HTML content and watermark flag.</param>
        /// <returns>An IActionResult containing the base64 encoded PDF and content type.</returns>
        [HttpPost("ConvertHtmlToPdfWithoutWatermarkJudgment")]
        [RequireHtmlSanitization]
        public async Task<IActionResult> ConvertHtmlToPdfWithoutWatermarkJudgment([FromBody] PdfRequest request)
        {
            try
            {
                var pdf = await _pdfService.ConvertHtmlToPdfWithBorderSplitAsync(request.Html, request.IsWatermark, WatermarkStyle.Tiled);
                Console.WriteLine("Start Convert base64");
                var base64 = Convert.ToBase64String(pdf);
                Console.WriteLine("End Convert base64");
                return Ok(new
                {
                    contentType = "application/pdf",
                    base64
                });
            }
            catch (SecurityException ex)
            {

                // إرجاع الـ JSON اللي عملناه في الـ Exception

                var errorDetails = System.Text.Json.JsonSerializer
                    .Deserialize<object>(ex.Message);

                return StatusCode(422, errorDetails);
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    message = "AnErrorOccurredPleaseContactSystemAdministrator"
                });
            }
        }

        /// <summary>
        /// Converts HTML content to a PDF document without applying a watermark, returning the result as a
        /// base64-encoded string.
        /// </summary>
        /// <param name="request">The PDF request containing the HTML content and watermark flag.</param>
        /// <returns>An IActionResult containing the PDF as a base64 string and the content type.</returns>
        [HttpPost("ConvertHtmlToPdfWithoutWatermarkLegal")]
        [RequireHtmlSanitization]
        public async Task<IActionResult> ConvertHtmlToPdfWithoutWatermarkLegal([FromBody] PdfRequest request)
        {
            try
            {
                var pdf = await _pdfService.ConvertHtmlToPdfWithBorderSplitAsync(request.Html, request.IsWatermark, WatermarkStyle.Tiled);
                Console.WriteLine("Start Convert base64");
                var base64 = Convert.ToBase64String(pdf);
                Console.WriteLine("End Convert base64");
                return Ok(new
                {
                    contentType = "application/pdf",
                    base64
                });
            }
            catch (SecurityException ex)
            {

                // إرجاع الـ JSON اللي عملناه في الـ Exception

                var errorDetails = System.Text.Json.JsonSerializer
                    .Deserialize<object>(ex.Message);

                return StatusCode(422, errorDetails);
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    message = "AnErrorOccurredPleaseContactSystemAdministrator"
                });
            }
        }

        /// <summary>
        /// Adds a text watermark to a PDF file provided as a file upload or by URL.
        /// </summary>
        /// <param name="request">The PDF watermark request containing either the uploaded file or the path to the PDF.</param>
        /// <returns>A result containing the watermarked PDF response or an error message.</returns>
        [HttpPost("AddWatermark")]
        [Consumes("multipart/form-data")]
        public async Task<Result<PdfWatermarkResponse>> AddWatermark([FromForm] PdfWatermarkRequest request)
        {
            try
            {
                Stream inputStream;

                if (request.File != null && request.File.Length > 0)
                {
                    // 1) ملف مرفوع مباشرة
                    inputStream = request.File.OpenReadStream();
                }
                else if (!string.IsNullOrWhiteSpace(request.Path))
                {
                    // 2) قراءة من الديسك (الأفضل)
                    var physicalPath = _urlHelperService.ToPhysicalPath(request.Path);

                    if (physicalPath != null)
                    {
                        inputStream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    }
                    else
                    {
                        // 3) fallback: تحميل عن طريق HTTP
                        var url = _urlHelperService.ToFullUrl(request.Path);

                        using var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                        httpRequest.Headers.Referrer = new Uri(_urlHelperService.GetBaseOrigin());

                        var httpClient = _httpClientFactory.CreateClient("WatermarkClient");
                        using var response = await httpClient.SendAsync(httpRequest);

                        if (!response.IsSuccessStatusCode)
                        {
                            Console.WriteLine($"[Watermark] Failed ({(int)response.StatusCode}) to fetch: {url}");
                            return Result<PdfWatermarkResponse>.Error(_sharedLocalizer["NotFound"] + $" ({url})");
                        }

                        var ms = new MemoryStream();
                        await response.Content.CopyToAsync(ms);
                        ms.Position = 0;
                        inputStream = ms;
                    }
                }
                else
                {
                    return Result<PdfWatermarkResponse>.Error(_sharedLocalizer["EitherFileOrPathRequired"]);
                }

                using (inputStream)
                {
                    // تأكد إن الملف PDF فعلاً (يمنع مشكلة "PDF header not found")
                    if (!await IsPdfAsync(inputStream))
                    {
                        return Result<PdfWatermarkResponse>.Error(
                            "The provided file is not a valid PDF (it may be an HTML page or the path is wrong).");
                    }

                    using var outputStream = new MemoryStream();

                    await _pdfWatermarkService.AddTextWatermark(
                        inputStream,
                        outputStream,
                        request.File?.FileName ?? request.Path,
                        WatermarkStyle.Tiled
                    );

                    var base64 = Convert.ToBase64String(outputStream.ToArray());

                    return Result<PdfWatermarkResponse>.Success(new PdfWatermarkResponse
                    {
                        FileName = "watermarked.pdf",
                        ContentType = "application/pdf",
                        Base64 = base64
                    });
                }
            }
            catch (Exception ex)
            {
                return Result<PdfWatermarkResponse>.Error("AnErrorOccurredPleaseContactSystemAdministrator");
            }
        }

        // بيقرا أول 5 bytes ويرجّع الـ stream لأوله
        private static async Task<bool> IsPdfAsync(Stream stream)
        {
            if (!stream.CanSeek)
                return false; // كل المصادر فوق seekable (FileStream / MemoryStream / IFormFile)

            var header = new byte[5];
            stream.Position = 0;
            var read = await stream.ReadAsync(header, 0, header.Length);
            stream.Position = 0;

            return read == 5 && header[0] == '%' && header[1] == 'P' && header[2] == 'D'
                             && header[3] == 'F' && header[4] == '-';
        }
    }

}
