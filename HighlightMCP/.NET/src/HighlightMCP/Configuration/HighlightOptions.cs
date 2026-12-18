namespace HighlightMCP.Configuration;

/// <summary>
/// Configuration options for the CAST Highlight REST API connection.
/// Populated from the "Highlight" section in appsettings.json.
/// </summary>
public sealed class HighlightOptions
{
    /// <summary>The configuration section name in appsettings.json.</summary>
    public const string SectionName = "Highlight";

    /// <summary>
    /// Base URL of the Highlight REST API, including the WS2 path segment.
    /// Example: https://rpa.casthighlight.com/Highlight/WS2/
    /// </summary>
    public string BaseUrl { get; set; } = "https://rpa.casthighlight.com/Highlight/WS2/";

    /// <summary>
    /// Bearer token for authentication (preferred method).
    /// Obtain from Highlight UI → User Settings → API Token Management.
    /// When set, takes priority over Username/Password.
    /// </summary>
    public string? BearerToken { get; set; }

    /// <summary>
    /// Username for Basic authentication.
    /// Use only when BearerToken is not configured.
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// Password for Basic authentication.
    /// Use only when BearerToken is not configured.
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Highlight company ID. Visible in the Highlight portal URL.
    /// Used by administration tools.
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// Default domain ID used by tools when no explicit domainId is supplied.
    /// Set this to avoid passing domainId on every tool call.
    /// </summary>
    public int DefaultDomainId { get; set; }

    /// <summary>HTTP request timeout in seconds. Default: 30.</summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>Returns true if any authentication credential is configured.</summary>
    public bool HasCredentials =>
        !string.IsNullOrWhiteSpace(BearerToken) ||
        (!string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password));
}
