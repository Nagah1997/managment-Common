
using _4EPlatform.Application.ClientGrpc.Notification;

namespace _4EPlatform.Application.Helpers
{
    public class TokenService : ITokenService
    {
        private IHttpContextAccessor _contextAccessor;
        private IConfiguration _configuration;

        public TokenService(IHttpContextAccessor contextAccessor, IConfiguration configuration)
        {
            _contextAccessor = contextAccessor;
            _configuration = configuration;
        }

        public async Task<CallOptions> AcquireToken()
        {
            var httpContext = _contextAccessor?.HttpContext;

            var acceptLanguage = httpContext != null ? httpContext.Request.Headers["Accept-Language"].ToString() : BackgroundAuthContext.AcceptLanguage;

            string? jwtToken = httpContext != null ? httpContext.Request.Headers["Authorization"] : BackgroundAuthContext.Token;
            if (string.IsNullOrWhiteSpace(jwtToken))
            {
                return new CallOptions();
            }

            if (jwtToken.StartsWith("Bearer "))
            {
                jwtToken = jwtToken.Substring("Bearer ".Length);
            }
            var metadata = new Metadata
            {
               { "Authorization", $"Bearer {jwtToken}" }
            };
            var callOptions = new CallOptions(metadata);
            return await Task.FromResult(callOptions);
        }

    }
}
