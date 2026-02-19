using Luma.Utilities.Auth.ApiAuthorization.Authorization;
using Luma.Utilities.Auth.ApiAuthorization.Caching;
using Luma.Utilities.Auth.ApiAuthorization.Checkers;
using Luma.Utilities.Auth.ApiAuthorization.Extensions;
using Luma.Utilities.Auth.ApiAuthorization.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Luma.Extensions.DependencyInjection;

public static class ApiAuthorizationServiceCollectionExtensions
{
    public static IServiceCollection AddLumaApiAuthorization(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
        => services.AddLumaApiAuthorization(configuration.GetSection(sectionName));

    public static IServiceCollection AddLumaApiAuthorization(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ApiAuthorizationOptions>(configuration);
        var options = configuration.Get<ApiAuthorizationOptions>() ?? new();

        return services.AddLumaApiAuthorization(options);
    }

    /// <summary>
    /// Bind configuration from IConfiguration (by section name) and allow extra runtime configuration (e.g. InternalRegistration).
    /// </summary>
    public static IServiceCollection AddLumaApiAuthorization(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName,
        Action<IServiceCollection> internalRegistration)
    {
        var section = configuration.GetSection(sectionName);

        // Bind JSON config first
        services.Configure<ApiAuthorizationOptions>(section);
        var options = section.Get<ApiAuthorizationOptions>() ?? new();

        // Assign the delegate for internal registration
        options.Internal.InternalRegistration = internalRegistration;

        // Call the main registration method
        return services.AddLumaApiAuthorization(options);
    }


    public static IServiceCollection AddLumaApiAuthorization(
        this IServiceCollection services,
        Action<ApiAuthorizationOptions> configure)
    {
        services.Configure(configure);
        var options = new ApiAuthorizationOptions();
        configure.Invoke(options);

        return services.AddLumaApiAuthorization(options);
    }

    private static IServiceCollection AddLumaApiAuthorization(
        this IServiceCollection services,
        ApiAuthorizationOptions options)
    {

        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddAuthorizationCore(options =>
        {
            // No pre-defined policies here; policies are dynamically named via PermissionAttribute
        });



        // Kill switch: no  if disabled
        if (!options.Enabled)
        {
            // Register a dummy "always succeed" handler
            services.AddSingleton<IAuthorizationHandler, AllowAllAuthorizationHandler>();
            services.AddAuthorizationCore();
            return services; // short-circuit if disabled
            
        }


        // Delegate mode-specific setup
        switch (options.Mode)
        {
            case PermissionResolutionMode.Internal:
                services.AddInternalPermissionResolution(options);
                break;

            case PermissionResolutionMode.Remote:
                services.AddRemotePermissionResolution(options);
                break;

            default:
                throw new InvalidOperationException($"Unsupported PermissionResolutionMode: {options.Mode}");
        }

        // Common services (used in both modes)
        services.AddScoped<IPermissionChecker, PermissionChecker>();
        services.AddScoped<PermissionCacheInvalidator>();
        services.AddScoped<PermissionCacheKeyGenerator>();
        services.AddScoped<IAuthorizationHandler, PermissionHandler>();


        return services;
    }
}