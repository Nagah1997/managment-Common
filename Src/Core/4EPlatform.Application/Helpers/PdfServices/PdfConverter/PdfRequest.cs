
namespace _4EPlatform.Application.Helpers.PdfServices.PdfConverter
{
    public class PdfRequest
    {
        [PreventInjectionScript]
        [PreventInjectionCSV]
        public string Html { get; set; }
    }
}
