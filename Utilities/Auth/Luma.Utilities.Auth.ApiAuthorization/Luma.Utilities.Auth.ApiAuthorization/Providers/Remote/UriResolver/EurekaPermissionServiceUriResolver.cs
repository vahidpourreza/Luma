using Luma.Utilities.Auth.ApiAuthorization.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Steeltoe.Discovery;
using Steeltoe.Discovery.Eureka;
using Steeltoe.Discovery.Eureka.AppInfo;

namespace Luma.Utilities.Auth.ApiAuthorization.Providers.Remote.UriResolver;

public sealed class EurekaPermissionServiceUriResolver : IPermissionServiceUriResolver
{
    private readonly DiscoveryClient _discoveryClient;
    private readonly ApiAuthorizationOptions _options;
    private readonly ILogger<EurekaPermissionServiceUriResolver> _logger;

    public EurekaPermissionServiceUriResolver(
        IDiscoveryClient discoveryClient,
        IOptions<ApiAuthorizationOptions> options,
        ILogger<EurekaPermissionServiceUriResolver> logger)
    {
        _discoveryClient = discoveryClient as DiscoveryClient ?? throw new ArgumentNullException(nameof(discoveryClient));
        _options = options.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Task<Uri> GetBaseUriAsync()
    {
        _logger.LogDebug("Resolving base URI for permission service {ServiceName}", _options.Remote.PermissionService.Name);

        Application? application = _discoveryClient.Applications?.GetRegisteredApplication(_options.Remote.PermissionService.Name);

        if (application == null || application.Instances == null || !application.Instances.Any())
        {
            // Fallback logic
            if (!string.IsNullOrEmpty(_options.Remote.PermissionService.BaseUriFallback))
            {
                _logger.LogWarning(
                    "No Eureka instances found for {ServiceName}. Falling back to configured BaseUriFallback: {FallbackUri}",
                    _options.Remote.PermissionService.Name,
                    _options.Remote.PermissionService.BaseUriFallback);

                return Task.FromResult(new Uri(_options.Remote.PermissionService.BaseUriFallback));
            }

            _logger.LogError(
                "No Eureka instances found for {ServiceName} and no BaseUriFallback configured.",
                _options.Remote.PermissionService.Name);

            throw new InvalidOperationException($"No service instance found for {_options.Remote.PermissionService.Name}");
        }

        var instance = application.Instances.First();

        // Prefer secure port if available
        var scheme = instance.IsSecurePortEnabled ? "https" : "http";
        var port = instance.IsSecurePortEnabled ? instance.SecurePort : instance.Port;
        var destinationAddress = $"{scheme}://{instance.HostName}:{port}";

        _logger.LogInformation(
            "Resolved Eureka instance for {ServiceName} at {DestinationAddress}",
            _options.Remote.PermissionService.Name,
            destinationAddress);

        return Task.FromResult(new Uri(destinationAddress));
    }
}
