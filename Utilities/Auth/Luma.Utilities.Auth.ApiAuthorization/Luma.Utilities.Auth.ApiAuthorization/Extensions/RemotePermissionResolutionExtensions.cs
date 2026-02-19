using Luma.Utilities.Auth.ApiAuthorization.Options;
using Luma.Utilities.Auth.ApiAuthorization.Providers.Remote;
using Luma.Utilities.Auth.ApiAuthorization.Providers.Remote.Authentication;
using Luma.Utilities.Auth.ApiAuthorization.Providers.Remote.PermissionProvider;
using Luma.Utilities.Auth.ApiAuthorization.Providers.Remote.UriResolver;
using Microsoft.Extensions.DependencyInjection;

namespace Luma.Utilities.Auth.ApiAuthorization.Extensions;

public static class RemotePermissionResolutionExtensions
{
    public static IServiceCollection AddRemotePermissionResolution(
        this IServiceCollection services,
        ApiAuthorizationOptions options)
    {

        // Remote-specific services
        services.AddScoped<IPermissionProvider, RemotePermissionProvider>();
        services.AddScoped<IPermissionServiceAuthentication, OAuth2PermissionServiceAuthentication>();
        services.AddScoped<IPermissionServiceUriResolver, EurekaPermissionServiceUriResolver>();

        var oidcHttpClient = services.AddHttpClient<IPermissionServiceAuthentication, OAuth2PermissionServiceAuthentication>();
        var permissionProviderHttpClient = services.AddHttpClient<IPermissionProvider, RemotePermissionProvider>(options.Remote.HttpClientFactoryName ?? "ApiAuthorization", client =>
        {
            client.DefaultRequestHeaders.Add("User-Agent", options.SoftwareName ?? "Luma.ApiAuthorization");
        });


        return services;
    }
}
