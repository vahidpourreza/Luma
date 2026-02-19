using IdentityModel.Client;
using Luma.Utilities.Auth.ApiAuthorization.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Luma.Utilities.Auth.ApiAuthorization.Providers.Remote.Authentication;

public class OAuth2PermissionServiceAuthentication : IPermissionServiceAuthentication
{
    private readonly HttpClient _httpClient;
    private readonly ApiAuthorizationOptions _options;
    private readonly ILogger<OAuth2PermissionServiceAuthentication> _logger;

    public OAuth2PermissionServiceAuthentication(
        HttpClient httpClient,
        IOptions<ApiAuthorizationOptions> options,
        ILogger<OAuth2PermissionServiceAuthentication> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<TokenResponse> LoginAsync()
    {
        _logger.LogDebug("Requesting discovery document from authority {Authority}", _options.Remote.OAuth.Authority);

        var discoveryDocument = await _httpClient.GetDiscoveryDocumentAsync(_options.Remote.OAuth.Authority);

        if (discoveryDocument.IsError)
        {
            _logger.LogError("Failed to retrieve discovery document from {Authority}. Error: {Error}",
                _options.Remote.OAuth.Authority, discoveryDocument.Error);

            throw new InvalidOperationException($"Discovery document request failed: {discoveryDocument.Error}");
        }

        _logger.LogTrace("Successfully retrieved discovery document. Token endpoint: {TokenEndpoint}",
            discoveryDocument.TokenEndpoint);

        var request = new ClientCredentialsTokenRequest
        {
            Address = discoveryDocument.TokenEndpoint,
            ClientId = _options.Remote.OAuth.ClientId,
            ClientSecret = _options.Remote.OAuth.ClientSecret,
            Scope = string.Join(',', _options.Remote.OAuth.Scopes),
        };

        _logger.LogDebug("Requesting client credentials token for client {ClientId} with scopes [{Scopes}]",
            request.ClientId, request.Scope);

        var tokenResponse = await _httpClient.RequestClientCredentialsTokenAsync(request);

        if (tokenResponse.IsError)
        {
            _logger.LogError("Token request failed for client {ClientId}. Error: {Error}",
                request.ClientId, tokenResponse.Error);

            throw new InvalidOperationException($"Token request failed: {tokenResponse.Error}");
        }

        _logger.LogInformation("Successfully retrieved access token for client {ClientId}. Expires in {ExpiresIn} seconds",
            request.ClientId, tokenResponse.ExpiresIn);

        return tokenResponse;
    }
}
