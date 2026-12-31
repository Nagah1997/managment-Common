namespace _4EPlatform.Application.ClientHttp.BCoreSmart
{
    /// <summary>
    /// Outcome of a call to the smart assistant service, holding the raw response as returned.
    /// </summary>
    public class BCoreSmartCallResult
    {
        public bool IsSuccess { get; set; }
        public int StatusCode { get; set; }

        /// <summary>The raw response body (JSON).</summary>
        public string? Content { get; set; }

        public string? Error { get; set; }
    }

    /// <summary>
    /// A single client for every bcoresmart endpoint, so one place builds and sends the request.
    /// Fields are passed as IEnumerable rather than a dictionary because some keys repeat
    /// (for example url and file).
    /// </summary>
    public interface IBCoreSmartClient
    {
        /// <summary>multipart/form-data — used by /chatbot.</summary>
        Task<BCoreSmartCallResult> SendMultipartAsync(
            string endpoint,
            IEnumerable<KeyValuePair<string, string?>> fields,
            IEnumerable<KeyValuePair<string, IFormFile>>? files = null,
            CancellationToken cancellationToken = default);

        /// <summary>application/x-www-form-urlencoded — used by the memory endpoints.</summary>
        Task<BCoreSmartCallResult> SendFormAsync(
            string method,
            string endpoint,
            IEnumerable<KeyValuePair<string, string?>> fields,
            CancellationToken cancellationToken = default);

        /// <summary>GET with a query string.</summary>
        Task<BCoreSmartCallResult> GetAsync(
            string endpoint,
            IEnumerable<KeyValuePair<string, string?>>? query = null,
            CancellationToken cancellationToken = default);
    }
}
