using _4EPlatform.Application.Features.SettingsFeatures.ExtractDocumentText.Command.Insert;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Settings
{
    public class ExtractDocumentTextController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Inserts extracted document text using the provided request. 
        /// </summary>
        /// <param name="DTO">The request containing the document text to insert.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the insert operation.</returns>
        [HttpPost]
        public async Task<Result<InsertExtractDocumentTextResponse>> Insert([FromForm] InsertExtractDocumentTextRequest DTO)
            => await _mediator.Send(new InsertExtractDocumentTextCommand { Request = DTO });
    }
}
