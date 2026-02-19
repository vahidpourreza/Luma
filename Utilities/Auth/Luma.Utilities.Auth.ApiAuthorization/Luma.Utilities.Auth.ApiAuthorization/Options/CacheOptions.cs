namespace Luma.Utilities.Auth.ApiAuthorization.Options;


public sealed class CacheOptions
{

    public CacheKeyFormat CacheKeyFormat { get; set; } = CacheKeyFormat.Base64;
    public CacheExpirationType CacheExpirationType { get; set; } = CacheExpirationType.Absolute;
    public int CacheExpirationInMinutes { get; set; } = 720; // 12 hours
}