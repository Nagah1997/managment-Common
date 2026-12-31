using Microsoft.AspNetCore.Hosting;

namespace _4EPlatform.Application.Helpers.UploadHelper
{
    public class UrlHelperService
    {
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public UrlHelperService(IConfiguration config, IWebHostEnvironment env)
        {
            _config = config;
            _env = env;
        }

        // "wwwroot/Uploads/x.pdf" أو "\Uploads\x.pdf" => "Uploads/x.pdf"
        private static string NormalizeRelative(string path)
        {
            path = path.Replace("\\", "/").TrimStart('/');

            const string webRoot = "wwwroot/";
            if (path.StartsWith(webRoot, StringComparison.OrdinalIgnoreCase))
                path = path.Substring(webRoot.Length);

            return path;
        }

        public string ToFullUrl(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return string.Empty;

            if (Uri.TryCreate(relativePath, UriKind.Absolute, out var abs) &&
                (abs.Scheme == Uri.UriSchemeHttp || abs.Scheme == Uri.UriSchemeHttps))
                return relativePath;

            var baseUrl = _config["AppSettings:BaseUrl"]!.TrimEnd('/');
            return $"{baseUrl}/{relativePath}";
        }

        public string? ToPhysicalPath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return null;

            // لو جاي URL كامل مش مسار داخلي
            if (Uri.TryCreate(relativePath, UriKind.Absolute, out var abs) &&
                (abs.Scheme == Uri.UriSchemeHttp || abs.Scheme == Uri.UriSchemeHttps))
                return null;

            var root = Path.GetFullPath(_env.WebRootPath);
            var full = Path.GetFullPath(Path.Combine(root, NormalizeRelative(relativePath)));

            // منع path traversal (../) والتأكد إن الملف موجود
            var rootWithSep = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;

            return full.StartsWith(rootWithSep, StringComparison.OrdinalIgnoreCase) && File.Exists(full)
                ? full
                : null;
        }

        public string GetBaseOrigin()
        {
            var baseUri = new Uri(_config["AppSettings:BaseUrl"]!);
            return $"{baseUri.Scheme}://{baseUri.Authority}".TrimEnd('/');
        }
    }
}
