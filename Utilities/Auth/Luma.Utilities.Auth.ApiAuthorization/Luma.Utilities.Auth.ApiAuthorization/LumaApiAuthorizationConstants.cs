
namespace Luma.Utilities.Auth.ApiAuthorization;

public static class LumaApiAuthorizationConstants
{
    public const string CacheKeyPrefix = "Luma:ApiAuthorization:Permissions";
    
    /// <summary>
    /// The prefix used to identify permission-based policies
    /// </summary>
    public const string PermissionPolicyPrefix = "PERMISSION::";
    
    /// <summary>
    /// The length of the permission policy prefix for string operations
    /// </summary>
    public static readonly int PermissionPolicyPrefixLength = PermissionPolicyPrefix.Length;

}