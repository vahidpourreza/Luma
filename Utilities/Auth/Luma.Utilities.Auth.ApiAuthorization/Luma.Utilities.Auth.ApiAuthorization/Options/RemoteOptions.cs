namespace Luma.Utilities.Auth.ApiAuthorization.Options;

public sealed class RemoteOptions
{
    /// <summary>
    /// OAuth client credentials settings.
    /// </summary>
    public OAuthOptions OAuth { get; set; } = new();

    /// <summary>
    /// Remote permission service configuration.
    /// </summary>
    public PermissionServiceOptions PermissionService { get; set; } = new();

    /// <summary>
    /// Name of HttpClient factory (for typed clients).
    /// </summary>
    public string? HttpClientFactoryName { get; set; }
}

