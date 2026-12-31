

namespace _4EPlatform.Application.Helpers.FileReader
{
    public static class FileReaderFactory
    {
        public static IFileReader GetFileReader(string extension)
        {
            switch (extension.ToLower())
            {
                case ".txt":
                    return new TxtFileReader();
                case ".docx":
                    return new DocxFileReader();
                case ".pdf":
                    return new PdfFileReader();
                default:
                    throw new NotSupportedException("File type not supported");
            }
        }
    }
}
