namespace Luma.Utilities.Auth.ApiAuthorization.Providers.Remote.UriResolver;

public interface IPermissionServiceUriResolver
{
    /// <summary>
    /// Resolves the base URI of the Permission service (via discovery or config).
    /// </summary>
    Task<Uri> GetBaseUriAsync();
}
