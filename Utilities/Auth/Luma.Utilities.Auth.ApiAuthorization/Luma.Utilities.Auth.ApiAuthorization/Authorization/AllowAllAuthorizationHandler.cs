using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

namespace Luma.Utilities.Auth.ApiAuthorization.Authorization;

/// <summary>
/// Authorization handler that automatically approves all authorization requirements.
/// This handler bypasses normal authorization checks and marks all requirements as successful.
/// 
/// WARNING: This handler should only be used in development, testing, or specific scenarios
/// where authorization checks need to be completely disabled for security reasons.
/// </summary>
public class AllowAllAuthorizationHandler : IAuthorizationHandler
{
    private readonly ILogger<AllowAllAuthorizationHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AllowAllAuthorizationHandler"/> class.
    /// </summary>
    /// <param name="logger">The logger instance for tracking authorization events.</param>
    public AllowAllAuthorizationHandler(ILogger<AllowAllAuthorizationHandler> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Handles authorization requirements by automatically approving all of them.
    /// </summary>
    /// <param name="context">The authorization handler context containing the requirements to evaluate.</param>
    /// <returns>A completed task indicating the authorization processing is finished.</returns>
    /// <remarks>
    /// This method iterates through all requirements in the context and explicitly marks
    /// each one as successful, effectively bypassing any actual authorization logic.
    /// </remarks>
    public Task HandleAsync(AuthorizationHandlerContext context)
    {
        _logger.LogWarning(
            "AllowAllAuthorizationHandler is bypassing authorization for {RequirementCount} requirements. " +
            "This should only be used in development/testing environments.",
            context.Requirements.Count());

        // Iterate through all authorization requirements in the current context
        foreach (var requirement in context.Requirements)
        {
            _logger.LogDebug("Bypassing authorization requirement: {RequirementType}", requirement.GetType().Name);
            // Explicitly mark each requirement as successful
            // This overrides any default authorization behavior
            context.Succeed(requirement);
        }

        _logger.LogInformation("All authorization requirements ({Count} total) have been automatically approved",
            context.Requirements.Count());

        // Return a completed task since this is a synchronous operation
        // that doesn't require any asynchronous processing
        return Task.CompletedTask;
    }
}