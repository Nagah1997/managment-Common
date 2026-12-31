using _4EPlatform.Application.Features.AiFeature.Command;
using _4EPlatform_Common_API.Controllers;

namespace _4EPlatform_API_Common.Controllers.Ai
{
    /// <summary>
    /// Smart assistant endpoints proxied to bcoresmart as they are, with no history recorded.
    /// </summary>
    public class AiController(IMediator _mediator) : BaseController
    {
        /// <summary>Reads the text out of files or urls — proxies /ocr.</summary>
        [HttpPost("Ocr")]
        public async Task<Result<SmartAiResponse>> Ocr([FromForm] SmartOcrRequest DTO)
            => await _mediator.Send(new SmartAiCommand("/ocr", DTO));

        /// <summary>Smart file analysis (تحليل ذكي للملف) — proxies /brief/v2.</summary>
        [HttpPost("Brief")]
        public async Task<Result<SmartAiResponse>> Brief([FromForm] SmartBriefRequest DTO)
            => await _mediator.Send(new SmartAiCommand("/brief/v2", DTO));

        /// <summary>Adds an instruction to the assistant memory — proxies /memory/instructions.</summary>
        [HttpPost("MemoryInstruction")]
        public async Task<Result<SmartAiResponse>> MemoryInstruction([FromForm] SmartMemoryInstructionRequest DTO)
            => await _mediator.Send(new SmartAiCommand("/memory/instructions", DTO, SmartAiTransport.Form, "POST"));

        /// <summary>Lists the assistant memory instructions — proxies /memory/instructions/list.</summary>
        [HttpGet("MemoryInstructions")]
        public async Task<Result<SmartAiResponse>> MemoryInstructions([FromQuery] SmartMemoryListRequest DTO)
            => await _mediator.Send(new SmartAiCommand("/memory/instructions/list", DTO, SmartAiTransport.Query, "GET"));

        /// <summary>Activates or deactivates the assistant memory — proxies /memory/service/activation.</summary>
        [HttpPatch("MemoryActivation")]
        public async Task<Result<SmartAiResponse>> MemoryActivation([FromForm] SmartMemoryActivationRequest DTO)
            => await _mediator.Send(new SmartAiCommand("/memory/service/activation", DTO, SmartAiTransport.Form, "PATCH"));
    }
}
