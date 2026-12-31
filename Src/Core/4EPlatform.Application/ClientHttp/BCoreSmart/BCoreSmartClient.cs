using System.Net.Http.Headers;

namespace _4EPlatform.Application.ClientHttp.BCoreSmart
{
    /// <summary>
    /// The actual client for the smart assistant service.
    ///
    /// This is the only place that builds a request and sends it to the remote service, since
    /// every endpoint shares nearly the same shape. BaseAddress and the timeout are
    /// configured at registration time in ServiceExtension.
    ///
    /// Authentication follows the same approach as TokenService: the caller's own Authorization
    /// header is forwarded as-is on every request, so no token is ever stored in configuration.
    /// The header is never echoed back in a result.
    /// </summary>
    public class BCoreSmartClient : IBCoreSmartClient
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public BCoreSmartClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BCoreSmartCallResult> SendMultipartAsync(
            string endpoint,
            IEnumerable<KeyValuePair<string, string?>> fields,
            IEnumerable<KeyValuePair<string, IFormFile>>? files = null,
            CancellationToken cancellationToken = default)
        {
            using var content = new MultipartFormDataContent();

            foreach (var field in fields)
            {
                if (field.Value is null) continue;
                content.Add(new StringContent(field.Value), field.Key);
            }

            var openedStreams = new List<Stream>();
            try
            {
                if (files is not null)
                {
                    foreach (var file in files)
                    {
                        if (file.Value is null || file.Value.Length == 0) continue;

                        var stream = file.Value.OpenReadStream();
                        openedStreams.Add(stream);

                        var fileContent = new StreamContent(stream);
                        fileContent.Headers.ContentType =
                            new MediaTypeHeaderValue(string.IsNullOrWhiteSpace(file.Value.ContentType)
                                ? "application/octet-stream"
                                : file.Value.ContentType);

                        content.Add(fileContent, file.Key, file.Value.FileName);
                    }
                }

                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint) { Content = content };
                return await SendAsync(request, cancellationToken);
            }
            finally
            {
                foreach (var stream in openedStreams)
                    await stream.DisposeAsync();
            }
        }

        public async Task<BCoreSmartCallResult> SendFormAsync(
            string method,
            string endpoint,
            IEnumerable<KeyValuePair<string, string?>> fields,
            CancellationToken cancellationToken = default)
        {
            var values = fields
                .Where(x => x.Value is not null)
                .Select(x => new KeyValuePair<string, string>(x.Key, x.Value!));

            using var request = new HttpRequestMessage(new HttpMethod(method), endpoint)
            {
                Content = new FormUrlEncodedContent(values)
            };

            return await SendAsync(request, cancellationToken);
        }

        public async Task<BCoreSmartCallResult> GetAsync(
            string endpoint,
            IEnumerable<KeyValuePair<string, string?>>? query = null,
            CancellationToken cancellationToken = default)
        {
            var url = endpoint;

            if (query is not null)
            {
                var parts = query
                    .Where(x => x.Value is not null)
                    .Select(x => $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value!)}")
                    .ToList();

                if (parts.Count > 0)
                    url = $"{endpoint}?{string.Join("&", parts)}";
            }

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            return await SendAsync(request, cancellationToken);
        }

        private async Task<BCoreSmartCallResult> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            ForwardAuthorization(request);

            try
            {
                using var response = await _httpClient.SendAsync(request, cancellationToken);
                var body = await response.Content.ReadAsStringAsync(cancellationToken);

                return new BCoreSmartCallResult
                {
                    IsSuccess = response.IsSuccessStatusCode,
                    StatusCode = (int)response.StatusCode,
                    Content = body,
                    Error = response.IsSuccessStatusCode ? null : body
                };
            }
            catch (TaskCanceledException)
            {
                return new BCoreSmartCallResult
                {
                    IsSuccess = false,
                    StatusCode = 504,
                    Error = "SmartServiceTimeout"
                };
            }
            catch (HttpRequestException ex)
            {
                return new BCoreSmartCallResult
                {
                    IsSuccess = false,
                    StatusCode = 503,
                    Error = ex.Message
                };
            }
        }

        /// <summary>
        /// Passes the caller's Authorization header straight through to the smart service,
        /// the same way TokenService does for the gRPC clients.
        /// </summary>
        private void ForwardAuthorization(HttpRequestMessage request)
        {
            var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();

            if (string.IsNullOrWhiteSpace(token))
                return;

            if (!token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                token = $"Bearer {token}";

            request.Headers.TryAddWithoutValidation("Authorization", token);
        }
    }
}
