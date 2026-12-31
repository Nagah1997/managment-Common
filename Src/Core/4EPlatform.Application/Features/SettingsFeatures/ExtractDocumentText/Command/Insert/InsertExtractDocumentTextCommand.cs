namespace _4EPlatform.Application.Features.SettingsFeatures.ExtractDocumentText.Command.Insert
{
    public class InsertExtractDocumentTextCommand : IRequest<Result<InsertExtractDocumentTextResponse>>
    {
        public InsertExtractDocumentTextRequest Request { get; set; } 
    }
}
