using Luma.Utilities.Auth.ApiAuthorization.Options;
using Microsoft.Extensions.DependencyInjection;

namespace Luma.Utilities.Auth.ApiAuthorization.Extensions;
public static class InternalPermissionResolutionExtensions
{
    public static IServiceCollection AddInternalPermissionResolution(
        this IServiceCollection services,
        ApiAuthorizationOptions options)
    {
        if (options.Internal.InternalRegistration is null)
        {
            throw new InvalidOperationException(
                "Internal permission resolution requires you to configure " +
                "ApiAuthorizationOptions.Internal.InternalRegistration to register your IPermissionProvider implementation.");
        }

        // Invoke the delegate now → actual service registration happens here
        options.Internal.InternalRegistration.Invoke(services);

        return services;
    }
}
