namespace Luma.Utilities.Auth.ApiAuthorization.Authorization;

/// <summary>
/// Utility class for building consistent permission policy names
/// </summary>
/// <remarks>
/// This class follows a naming convention that helps identify authorization policies
/// specifically created for permission-based authorization throughout the application
/// </remarks>
public static class PermissionPolicyBuilder
{
    /// <summary>
    /// Creates a standardized policy name for a given permission string
    /// </summary>
    /// <param name="permission">The permission identifier (e.g., "Software.Module.Service.Controller.Action")</param>
    /// <returns>
    /// A formatted policy name with the permission policy prefix followed by the permission string
    /// Example: "PERMISSION::Software.Module.Service.Controller.Action"
    /// </returns>
    /// <remarks>
    /// This naming convention serves two purposes:
    /// 1. Easily distinguishes permission-based policies from other authorization policies
    /// 2. Allows the PermissionPolicyProvider to identify and process these policies correctly
    /// </remarks>
    public static string BuildPolicyName(string permission) 
        => $"{LumaApiAuthorizationConstants.PermissionPolicyPrefix}{permission}";
}