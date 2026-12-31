using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text;
using System.Text.RegularExpressions;

namespace _4EPlatform.Application.Helpers.FileReader
{
    public class DocxFileReader : IFileReader
    {
        public async Task<string> ReadAsync(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            using var doc = WordprocessingDocument.Open(stream, false);

            var body = doc.MainDocumentPart?.Document?.Body;
            if (body == null) return string.Empty;

            var sb = new StringBuilder();

            foreach (var element in body.ChildElements)
            {
                if (element is Paragraph p)
                {
                    bool isBullet =
                        p.ParagraphProperties?.NumberingProperties != null;

                    var paragraphText = p.InnerText?.Trim();

                    if (isBullet &&
                        !string.IsNullOrEmpty(paragraphText) &&
                        !paragraphText.StartsWith("•") &&
                        !paragraphText.StartsWith("-"))
                    {
                        sb.Append("• ");
                    }

                    foreach (var run in p.Elements<Run>())
                    {
                        foreach (var child in run.ChildElements)
                        {
                            if (child is Text t) sb.Append(t.Text);
                            else if (child is Break) sb.AppendLine();
                            else if (child is TabChar) sb.Append(" ");
                        }
                    }

                    sb.AppendLine();
                }
                else if (element is Table table)
                {
                    foreach (var row in table.Elements<TableRow>())
                    {
                        foreach (var cell in row.Elements<TableCell>())
                        {
                            sb.Append(cell.InnerText).Append(" | ");
                        }
                        sb.AppendLine();
                    }
                    sb.AppendLine();
                }
            }
            return CleanText(sb.ToString());
        }
        private static string CleanText(string text)
        {
            // توحيد شكل السطور
            text = text.Replace("\r\n\n", "\r\n")
                       .Replace("\n", "\r\n");

            // شيل الأسطر الفاضية الزيادة
            text = Regex.Replace(text, @"(\r?\n){3,}", "\r\n\r\n");

            return text.Trim();
        }

    }
}