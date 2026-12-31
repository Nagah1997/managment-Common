using UglyToad.PdfPig;
using Microsoft.AspNetCore.Http;
using System.Text;

namespace _4EPlatform.Application.Helpers.FileReader
{
    public class PdfFileReader : IFileReader
    {
        public async Task<string> ReadAsync(IFormFile file)
        {
            using var memory = new MemoryStream();
            await file.CopyToAsync(memory);
            memory.Position = 0;

            var sb = new StringBuilder();

            using (var pdf = UglyToad.PdfPig.PdfDocument.Open(memory))
            {
                foreach (var page in pdf.GetPages())
                {
                    sb.AppendLine(page.Text);
                }
            }

            return sb.ToString();
        }
    }
}
