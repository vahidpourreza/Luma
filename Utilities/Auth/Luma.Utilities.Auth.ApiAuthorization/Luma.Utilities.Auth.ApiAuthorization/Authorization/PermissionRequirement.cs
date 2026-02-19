using Microsoft.AspNetCore.Authorization;

namespace Luma.Utilities.Auth.ApiAuthorization.Authorization;

/// <summary>
/// Represents an authorization requirement based on a specific permission
/// </summary>
/// <remarks>
/// This requirement is used by the authorization system to enforce permission-based access control.
/// It carries the permission string that must be satisfied for authorization to succeed.
/// </remarks>
public sealed class PermissionRequirement : IAuthorizationRequirement
{
    /// <summary>
    /// Gets the permission string that must be granted for authorization to succeed
    /// </summary>
    /// <value>
    /// The permission identifier in format "Software.Module.Service.Controller.Action"
    /// </value>
    public string Permission { get; }

    /// <summary>
    /// Initializes a new instance of the PermissionRequirement class
    /// </summary>
    /// <param name="permission">The permission string required for authorization</param>
    /// <remarks>
    /// The permission string should follow the consistent naming convention used throughout
    /// the application's permission system (e.g., "Software.Users.Read", "Software.Products.Write")
    /// </remarks>
    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }
}