using Luma.Utilities.Auth.ApiAuthorization.Models;

namespace Luma.Utilities.Auth.ApiAuthorization.Checkers;

public interface IPermissionChecker
{
    /// <summary>
    /// Checks whether the current user has a given permission.
    /// Returns a rich Decision object with reason and rule ID.
    /// </summary>
    Task<Decision> HasPermissionAsync(string permission);

    /// <summary>
    /// Bulk check – useful for endpoints with multiple required permissions.
    /// </summary>
    Task<IReadOnlyCollection<Decision>> HasPermissionsAsync(IEnumerable<string> permissions);
}
