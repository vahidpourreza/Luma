using IdentityModel.Client;
using Luma.Extensions.Serializers.Abstractions;
using Luma.Extensions.UsersManagement.Abstractions;
using Luma.Utilities.Auth.ApiAuthorization.Models;
using Luma.Utilities.Auth.ApiAuthorization.Options;
using Luma.Utilities.Auth.ApiAuthorization.Providers.Remote.Authentication;
using Luma.Utilities.Auth.ApiAuthorization.Providers.Remote.UriResolver;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Luma.Utilities.Auth.ApiAuthorization.Providers.Remote.PermissionProvider;

public sealed class RemotePermissionProvider : IPermissionProvider
{
    private readonly HttpClient _httpClient;
    private readonly IPermissionServiceAuthentication _auth;
    private readonly IPermissionServiceUriResolver _uriResolver;
    private readonly IJsonSerializer _serializer;
    private readonly ILogger<RemotePermissionProvider> _logger;
    private readonly ApiAuthorizationOptions _options;

    public RemotePermissionProvider(
        HttpClient httpClient,
        IPermissionServiceAuthentication auth,
        IPermissionServiceUriResolver uriResolver,
        IJsonSerializer serializer,
        IUserInfoService userInfoService,
        IOptions<ApiAuthorizationOptions> options,
        ILogger<RemotePermissionProvider> logger)
    {
        _httpClient = httpClient;
        _auth = auth;
        _uriResolver = uriResolver;
        _serializer = serializer;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<UserPermissionSet>> GetPermissionsAsync(string userId)
    {
        _logger.LogDebug("Starting remote permission fetch for user {UserId}", userId);

        // 1. Resolve base URI
        var baseUri = await _uriResolver.GetBaseUriAsync();
        _httpClient.BaseAddress = baseUri;
        _logger.LogTrace("Resolved Permission service base URI: {BaseUri}", baseUri);

        // 2. Auth (if required)
        if (_options.Remote.OAuth.Enabled)
        {
            _logger.LogTrace("OAuth is enabled, requesting access token...");
            var token = await _auth.LoginAsync();

            if (string.IsNullOrWhiteSpace(token?.AccessToken))
            {
                _logger.LogError("Access token fetch failed for user {UserId}", userId);
                throw new InvalidOperationException("Failed to acquire access token for remote permission service.");
            }

            _httpClient.SetBearerToken(token.AccessToken);
            _logger.LogDebug("Successfully acquired and set access token (length {TokenLength})", token.AccessToken.Length);
        }

        // 3. Build request
        
        var userIdParamName = _options.Remote.PermissionService.QueryParameterName;
        var endpoint = $"{_options.Remote.PermissionService.Path}?{userIdParamName}={Uri.EscapeDataString(userId)}";
        _logger.LogInformation("Requesting remote permissions from {Endpoint}", endpoint);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.GetAsync(endpoint);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "HTTP request to permission service failed for user {UserId}", userId);
            throw;
        }

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            _logger.LogWarning(
                "Permission service responded with {StatusCode} for user {UserId}. Body: {Body}",
                (int)response.StatusCode, userId, body);

            response.EnsureSuccessStatusCode(); // re-throw for middleware handling
        }

        // 4. Deserialize response
        var json = await response.Content.ReadAsStringAsync();
        _logger.LogTrace("Raw JSON permissions payload for user {UserId}: {Json}", userId, json);

        try
        {
            var permissions = _serializer.Deserialize<IReadOnlyCollection<UserPermissionSet>>(json);
            _logger.LogDebug("Successfully parsed {Count} permission sets for user {UserId}", permissions?.Count ?? 0, userId);

            return permissions ?? Array.Empty<UserPermissionSet>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to deserialize permission response for user {UserId}", userId);
            throw;
        }
    }
}
