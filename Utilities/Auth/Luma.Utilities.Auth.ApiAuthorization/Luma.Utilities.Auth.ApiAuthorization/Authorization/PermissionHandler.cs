
using Luma.Utilities.Auth.ApiAuthorization.Checkers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

namespace Luma.Utilities.Auth.ApiAuthorization.Authorization;

public sealed class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IPermissionChecker _checker;
    private readonly ILogger<PermissionHandler> _logger;

    public PermissionHandler(IPermissionChecker checker, ILogger<PermissionHandler> logger)
    {
        _checker = checker;
        _logger = logger;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        try
        {
            var decision = await _checker.HasPermissionAsync(requirement.Permission);

            if (decision.Allowed)
            {
                context.Succeed(requirement);
                _logger.LogDebug("Permission {Permission} granted via policy.", requirement.Permission);
            }
            else
            {
                _logger.LogWarning("Permission {Permission} denied: {Reason}", requirement.Permission, decision.Reason);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking permission {Permission}", requirement.Permission);
        }
    }
}
