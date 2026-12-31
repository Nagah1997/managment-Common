namespace _4EPlatform.Application.ClientGrpc.Notification
{
    public static class BackgroundAuthContext
    {
        private static readonly AsyncLocal<string?> _token = new();
        private static readonly AsyncLocal<string?> _acceptLanguage = new();

        public static string? Token
        {
            get => _token.Value;
            set => _token.Value = value;
        }

        public static string? AcceptLanguage
        {
            get => _acceptLanguage.Value;
            set => _acceptLanguage.Value = value;
        }
    }
}
