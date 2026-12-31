using _4EPlatform.Application.ClientHttp.BCoreSmart;

namespace _4EPlatform.Application.Features.AiFeature.Command
{
    /// <summary>
    /// Proxies a request to bcoresmart and returns its response untouched. Unlike the Studies
    /// API nothing is recorded: no history, no stored files.
    /// </summary>
    public class SmartAiHandler(
        IBCoreSmartClient _bCoreSmartClient,
        IStringLocalizer<SharedResource> _stringLocalizer)
        : IRequestHandler<SmartAiCommand, Result<SmartAiResponse>>
    {
        public async Task<Result<SmartAiResponse>> Handle(SmartAiCommand command, CancellationToken cancellationToken)
        {
            var fields = command.Request.ToFields();

            var call = command.Transport switch
            {
                SmartAiTransport.Multipart => await _bCoreSmartClient.SendMultipartAsync(
                    command.Endpoint, fields, command.Request.ToFiles(), cancellationToken),

                SmartAiTransport.Form => await _bCoreSmartClient.SendFormAsync(
                    command.Method, command.Endpoint, fields, cancellationToken),

                _ => await _bCoreSmartClient.GetAsync(command.Endpoint, fields, cancellationToken)
            };

            if (!call.IsSuccess)
                return Result<SmartAiResponse>.Error(
                    _stringLocalizer[call.StatusCode == 504 ? "SmartServiceTimeout" : "SmartServiceFailed"]);

            return Result<SmartAiResponse>.Success(new SmartAiResponse
            {
                StatusCode = call.StatusCode,
                Result = call.Content
            }, _stringLocalizer["RetrievedSuccessfully"]);
        }
    }
}
