namespace Luma.Utilities.Auth.ApiAuthorization.Options;

public sealed class PermissionServiceOptions
{
    /// <summary>
    /// Logical name of the service (for discovery).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Relative path to the permissions endpoint.
    /// </summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// Base URI if discovery fails.
    /// </summary>
    public string? BaseUriFallback { get; set; }
    
    /// <summary>
    /// Query parameter name for user ID (default: "userId")
    /// </summary>
    public string QueryParameterName { get; set; } = "userId";
    
}
