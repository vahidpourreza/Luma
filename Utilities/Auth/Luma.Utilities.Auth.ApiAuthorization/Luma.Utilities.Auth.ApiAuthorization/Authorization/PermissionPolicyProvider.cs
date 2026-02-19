using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Luma.Utilities.Auth.ApiAuthorization.Authorization;

/// <summary>
/// Custom authorization policy provider that handles permission-based policies
/// </summary>
/// <remarks>
/// This provider intercepts policy requests for permission-based authorization and creates
/// appropriate policies with PermissionRequirement. For all other policies, it falls back
/// to the default ASP.NET Core policy provider.
/// </remarks>
public class PermissionPolicyProvider : IAuthorizationPolicyProvider
{
    private readonly DefaultAuthorizationPolicyProvider _fallback;

    /// <summary>
    /// Initializes a new instance of the PermissionPolicyProvider
    /// </summary>
    /// <param name="serviceProvider">The service provider for resolving dependencies</param>
    /// <remarks>
    /// Creates a fallback provider to handle non-permission policies while maintaining
    /// compatibility with the standard ASP.NET Core authorization system
    /// </remarks>
    public PermissionPolicyProvider(IServiceProvider serviceProvider)
    {
        // fallback for other policies
        var options = serviceProvider.GetRequiredService<IOptions<AuthorizationOptions>>();
        _fallback = new DefaultAuthorizationPolicyProvider(options);
    }

    /// <summary>
    /// Gets an authorization policy for the specified policy name
    /// </summary>
    /// <param name="policyName">The name of the policy to retrieve</param>
    /// <returns>
    /// A permission-based policy if the name starts with the permission policy prefix, otherwise
    /// delegates to the fallback provider for standard policies
    /// </returns>
    /// <remarks>
    /// This method is the core of the permission system - it recognizes permission policies
    /// by their naming convention and creates appropriate AuthorizationPolicy objects
    /// with PermissionRequirement
    /// </remarks>
    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        // Check if this is a permission-based policy request
        if (policyName.StartsWith(LumaApiAuthorizationConstants.PermissionPolicyPrefix))
        {
            // Extract the actual permission string by removing the permission policy prefix
            var permission = policyName.Substring(LumaApiAuthorizationConstants.PermissionPolicyPrefixLength);

            // Build a new authorization policy with the permission requirement
            var policy = new AuthorizationPolicyBuilder()
                .AddRequirements(new PermissionRequirement(permission))
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(policy);
        }

        // For non-permission policies, use the default provider
        return _fallback.GetPolicyAsync(policyName);
    }

    /// <summary>
    /// Gets the default authorization policy
    /// </summary>
    /// <returns>The default policy from the fallback provider</returns>
    /// <remarks>
    /// Delegates to the default provider to maintain consistency with ASP.NET Core's
    /// standard authorization behavior for unprotected endpoints
    /// </remarks>
    public Task<AuthorizationPolicy?> GetDefaultPolicyAsync()
        => _fallback.GetDefaultPolicyAsync();
    
    /// <summary>
    /// Gets the fallback authorization policy
    /// </summary>
    /// <returns>The fallback policy from the fallback provider</returns>
    /// <remarks>
    /// Used when no specific policy is defined, ensuring compatibility with
    /// the broader ASP.NET Core authorization ecosystem
    /// </remarks>
    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
        => _fallback.GetFallbackPolicyAsync();
}