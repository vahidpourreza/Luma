using Luma.Utilities.Auth.ApiAuthorization.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace Luma.Utilities.Auth.ApiAuthorization.Attributes;


/// <summary>
/// Decorate controllers/actions with [Permission("Software.Module.Service.Controller.Action")]
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public class PermissionAttribute : AuthorizeAttribute
{
    public PermissionAttribute(string permission)
    {
        Policy = PermissionPolicyBuilder.BuildPolicyName(permission);
    }
}
