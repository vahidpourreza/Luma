using Luma.Extensions.Caching.Abstractions;
using Luma.Utilities.Auth.ApiAuthorization.Extensions;
using Luma.Utilities.Auth.ApiAuthorization.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Luma.Utilities.Auth.ApiAuthorization.Caching;

public sealed class PermissionCacheInvalidator
{
    private readonly ICacheAdapter _cache;
    private readonly PermissionCacheKeyGenerator _permissionCacheKeyGenerator;
    private readonly ApiAuthorizationOptions _options;
    private readonly ILogger<PermissionCacheInvalidator> _logger;

    public PermissionCacheInvalidator(
        ICacheAdapter cache,
        IOptions<ApiAuthorizationOptions> options,
        PermissionCacheKeyGenerator permissionCacheKeyGenerator,
        ILogger<PermissionCacheInvalidator> logger)
    {
        _cache = cache;
        _permissionCacheKeyGenerator = permissionCacheKeyGenerator;
        _options = options.Value;
        _logger = logger;
    }

    public void Invalidate(string userId)
    {
        var cacheKey = _permissionCacheKeyGenerator.GeneratePermissionCacheKey(userId);
        _logger.LogInformation("Invalidating permission cache for user {UserId} with key {CacheKey}", userId, cacheKey);
        _cache.RemoveCache(cacheKey);
    }
}
