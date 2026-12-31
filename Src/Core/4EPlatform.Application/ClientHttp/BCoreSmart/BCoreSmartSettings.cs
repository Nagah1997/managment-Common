namespace _4EPlatform.Application.ClientHttp.BCoreSmart
{
    /// <summary>
    /// Settings of the smart assistant service (bcoresmart).
    /// Bound from the appsettings section "BCoreSmart".
    /// </summary>
    public class BCoreSmartSettings
    {
        public const string SectionName = "BCoreSmart";

        public string BaseUrl { get; set; } = string.Empty;
    }
}
