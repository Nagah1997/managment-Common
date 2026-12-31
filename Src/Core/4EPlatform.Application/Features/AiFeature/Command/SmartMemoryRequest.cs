namespace _4EPlatform.Application.Features.AiFeature.Command
{
    /// <summary>
    /// The instructional memory endpoints configure the assistant itself rather than acting on a
    /// record, so there is no reference id. The domain says which product the instructions belong
    /// to and comes from the caller, since this API serves more than one.
    /// </summary>
    public abstract class SmartMemoryBaseRequest : ISmartAiRequest
    {
        public string ServiceName { get; set; } = string.Empty;

        /// <summary>One of: judgment_classification, litigation, studies.</summary>
        public string Domain { get; set; } = string.Empty;

        public abstract List<KeyValuePair<string, string?>> ToFields();

        public List<KeyValuePair<string, IFormFile>> ToFiles() => new();
    }

    /// <summary>POST /memory/instructions — adds an instruction to the assistant memory.</summary>
    public class SmartMemoryInstructionRequest : SmartMemoryBaseRequest
    {
        public string Instruction { get; set; } = string.Empty;

        public override List<KeyValuePair<string, string?>> ToFields() => new()
        {
            new("service_name", ServiceName),
            new("domain", Domain),
            new("instruction", Instruction)
        };
    }

    /// <summary>GET /memory/instructions/list — lists the stored instructions.</summary>
    public class SmartMemoryListRequest : SmartMemoryBaseRequest
    {
        public override List<KeyValuePair<string, string?>> ToFields() => new()
        {
            new("service_name", ServiceName),
            new("domain", Domain)
        };
    }

    /// <summary>PATCH /memory/service/activation — activates or deactivates the memory.</summary>
    public class SmartMemoryActivationRequest : SmartMemoryBaseRequest
    {
        public bool IsActive { get; set; }

        public override List<KeyValuePair<string, string?>> ToFields() => new()
        {
            new("service_name", ServiceName),
            new("domain", Domain),
            new("is_active", IsActive ? "true" : "false")
        };
    }
}
