using Luma.Extensions.Caching.Abstractions;
using Luma.Extensions.UsersManagement.Abstractions;
using Luma.Utilities.Auth.ApiAuthorization.Caching;
using Luma.Utilities.Auth.ApiAuthorization.Extensions;
using Luma.Utilities.Auth.ApiAuthorization.Models;
using Luma.Utilities.Auth.ApiAuthorization.Options;
using Luma.Utilities.Auth.ApiAuthorization.Providers.Remote;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Luma.Utilities.Auth.ApiAuthorization.Checkers;

public sealed class PermissionChecker : IPermissionChecker
{
    private readonly IPermissionProvider _provider;
    private readonly ICacheAdapter _cache;
    private readonly IUserInfoService _userInfo;
    private readonly PermissionCacheKeyGenerator _permissionCacheKeyGenerator;
    private readonly ApiAuthorizationOptions _options;
    private readonly ILogger<PermissionChecker> _logger;

    public PermissionChecker(
        IPermissionProvider provider,
        ICacheAdapter cache,
        IUserInfoService userInfo,
        PermissionCacheKeyGenerator permissionCacheKeyGenerator,
        IOptions<ApiAuthorizationOptions> options,
        ILogger<PermissionChecker> logger)
    {
        _provider = provider;
        _cache = cache;
        _userInfo = userInfo;
        _permissionCacheKeyGenerator = permissionCacheKeyGenerator;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Decision> HasPermissionAsync(string permission)
    {
        var userId = _userInfo.UserIdOrDefault();
        var cacheKey = _permissionCacheKeyGenerator.GeneratePermissionCacheKey(userId);

        _logger.LogTrace("Checking permission {Permission} for user {UserId} with cache key {CacheKey}",
            permission, userId, cacheKey);

        // --- 1. Try cache
        var sets = _cache.Get<IReadOnlyCollection<UserPermissionSet>>(cacheKey);
        if (sets == null)
        {
            _logger.LogInformation("Cache miss for {UserId}. Fetching permissions from provider...", userId);

            try
            {
                sets = await _provider.GetPermissionsAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch permissions from provider for {UserId}", userId);
                throw;
            }

            if (sets != null && sets.Any())
            {
                _logger.LogDebug("Fetched {Count} permission sets for user {UserId}. Caching with {ExpirationType} expiration ({Minutes} min)",
                    sets.Count, userId, _options.Cache.CacheExpirationType, _options.Cache.CacheExpirationInMinutes);

                switch (_options.Cache.CacheExpirationType)
                {
                    case CacheExpirationType.Absolute:
                        _cache.Add(cacheKey, sets,
                            DateTime.Now.AddMinutes(_options.Cache.CacheExpirationInMinutes),
                            null);
                        break;

                    case CacheExpirationType.Sliding:
                        _cache.Add(cacheKey, sets,
                            null,
                            TimeSpan.FromMinutes(_options.Cache.CacheExpirationInMinutes));
                        break;

                    default:
                        _logger.LogError("Invalid cache expiration type: {ExpirationType}", _options.Cache.CacheExpirationType);
                        throw new InvalidOperationException($"Invalid cache expiration type: {_options.Cache.CacheExpirationType}");
                }
            }
            else
            {
                _logger.LogWarning("Provider returned no permissions for {UserId}", userId);
            }
        }
        else
        {
            _logger.LogDebug("Cache hit for {UserId}. Retrieved {Count} permission sets", userId, sets.Count);
        }

        // --- 2. Find relevant app permission set

        // Find relevant app in memory
        var relevant = sets?.FirstOrDefault(s =>
            s.Application.Equals(_options.SoftwareName, StringComparison.OrdinalIgnoreCase));


        if (relevant == null)
        {
            _logger.LogWarning("No permission set found for software {SoftwareName} and user {UserId}",
                _options.SoftwareName, userId);

            return Decision.Deny("No relevant permission set", $"PERM::{permission}");
        }

        var granted = relevant.Permissions.Contains(permission);
        if (granted)
        {
            _logger.LogInformation("Permission {Permission} GRANTED for user {UserId} in software {SoftwareName}",
                permission, userId, _options.SoftwareName);

            return Decision.Allow("Permission granted", $"PERM::{permission}");
        }

        _logger.LogInformation("Permission {Permission} DENIED for user {UserId} in software {SoftwareName}",
            permission, userId, _options.SoftwareName);

        return Decision.Deny("Missing permission", $"PERM::{permission}");
    }

    public async Task<IReadOnlyCollection<Decision>> HasPermissionsAsync(IEnumerable<string> permissions)
    {
        var results = new List<Decision>();

        foreach (var perm in permissions)
        {
            var decision = await HasPermissionAsync(perm);
            results.Add(decision);
        }

        _logger.LogDebug("Batch permission check completed for user {UserId}: {Results}",
            _userInfo.UserIdOrDefault(),
            string.Join(", ", results.Select(r => $"{r.RuleId}={r.Allowed}")));

        return results;
    }



}
