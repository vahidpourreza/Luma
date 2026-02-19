using IdentityModel.Client;

namespace Luma.Utilities.Auth.ApiAuthorization.Providers.Remote.Authentication;

public interface IPermissionServiceAuthentication
{
    /// <summary>
    /// Fetches a client_credentials token to talk to permission service.
    /// </summary>
    Task<TokenResponse> LoginAsync();
}
