using _4EPlatform.Application.Helpers.PdfConverter;

namespace _4EPlatform.Application.Helpers.PdfServices.PdfWatermark
{
    public interface IPdfWatermarkService
    {
        Task AddTextWatermark(Stream inputFile, Stream outputPdf, string fileName, WatermarkStyle watermarkStyle);
    }
}