namespace _4EPlatform.Application.Features.AiFeature.Command
{
    /// <summary>How a request is sent to bcoresmart.</summary>
    public enum SmartAiTransport
    {
        Multipart = 1,  // multipart/form-data
        Form = 2,       // application/x-www-form-urlencoded
        Query = 3       // GET + query string
    }

    /// <summary>A call to one bcoresmart endpoint, passed through as it is.</summary>
    public class SmartAiCommand : IRequest<Result<SmartAiResponse>>
    {
        public string Endpoint { get; }
        public ISmartAiRequest Request { get; }
        public SmartAiTransport Transport { get; }

        /// <summary>HTTP method. Only matters for Form (POST vs PATCH).</summary>
        public string Method { get; }

        public SmartAiCommand(
            string endpoint,
            ISmartAiRequest request,
            SmartAiTransport transport = SmartAiTransport.Multipart,
            string method = "POST")
        {
            Endpoint = endpoint;
            Request = request;
            Transport = transport;
            Method = method;
        }
    }

    public class SmartAiResponse
    {
        public int StatusCode { get; set; }
        public string? Result { get; set; }
    }
}
