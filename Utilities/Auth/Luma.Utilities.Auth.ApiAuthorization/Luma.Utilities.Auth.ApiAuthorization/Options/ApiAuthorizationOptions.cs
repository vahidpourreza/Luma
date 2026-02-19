namespace Luma.Utilities.Auth.ApiAuthorization.Options;

public sealed class ApiAuthorizationOptions
{
    /// <summary>
    /// Global toggle to enable/disable API authorization.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// How to resolve permissions (local DB vs remote HTTP).
    /// </summary>
    public PermissionResolutionMode Mode { get; set; } = PermissionResolutionMode.Remote;

    /// <summary>
    /// Caching configuration (applies to both modes).
    /// </summary>
    public CacheOptions Cache { get; set; } = new();

    /// <summary>
    /// Current Service softwarePart Software name (helps namespacing permissions).
    /// </summary>
    public string SoftwareName { get; set; } = string.Empty;

    /// <summary>
    /// Extra config if mode is Remote (HTTP call).
    /// </summary>
    public RemoteOptions Remote { get; set; } = new();

    /// <summary>
    /// Extra config if mode is Internal (direct query).
    /// </summary>
    public InternalOptions Internal { get; set; } = new();


}