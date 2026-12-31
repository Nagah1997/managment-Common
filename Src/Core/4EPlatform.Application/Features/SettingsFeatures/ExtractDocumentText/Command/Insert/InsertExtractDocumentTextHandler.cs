using _4EPlatform.Application.Helpers.FileReader;

namespace _4EPlatform.Application.Features.SettingsFeatures.ExtractDocumentText.Command.Insert
{
    public class InsertExtractDocumentTextHandler()
        : IRequestHandler<InsertExtractDocumentTextCommand, Result<InsertExtractDocumentTextResponse>>
    {
        /// <summary>
        /// Processes a command to extract and insert document text from a provided file.
        /// </summary>
        /// <param name="request">The command containing the file information for extraction.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the inserted document text response or an error if the file type is unsupported.</returns>

        public async Task<Result<InsertExtractDocumentTextResponse>> Handle(InsertExtractDocumentTextCommand request, CancellationToken cancellationToken)
        {
            var file = request.Request.File;

            var extension = Path.GetExtension(file.FileName);

            var reader = FileReaderFactory.GetFileReader(extension);

            if (reader == null)
            {
                return Result<InsertExtractDocumentTextResponse>.Error("FileNotFound");
            }

            var text = await reader.ReadAsync(file) ?? string.Empty;

            return Result<InsertExtractDocumentTextResponse>.Success(
                new InsertExtractDocumentTextResponse
                {
                    DocumentText = text
                });
        }
    }
}
