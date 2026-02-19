using Luma.Utilities.Auth.ApiAuthorization.Extensions;
using Luma.Utilities.Auth.ApiAuthorization.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Luma.Utilities.Auth.ApiAuthorization.Caching;

public sealed class PermissionCacheKeyGenerator
{
    private readonly ILogger<PermissionCacheKeyGenerator> _logger;
    private readonly ApiAuthorizationOptions _options;

    public PermissionCacheKeyGenerator(IOptions<ApiAuthorizationOptions> options, ILogger<PermissionCacheKeyGenerator> logger)
    {
        _logger = logger;
        _options = options.Value;
    }

    public string GeneratePermissionCacheKey(string userId)
    {
        // Cache key is per user only, shared across services 
        var cacheKeyText = $"{LumaApiAuthorizationConstants.CacheKeyPrefix}:{userId}";

        var cacheKey = _options.Cache.CacheKeyFormat == CacheKeyFormat.Base64
            ? cacheKeyText.ToBase64Encode()
            : cacheKeyText;

        _logger.LogTrace("Generated cache key {CacheKey} for user {UserId}", cacheKey, userId);

        return cacheKey;
    }
}