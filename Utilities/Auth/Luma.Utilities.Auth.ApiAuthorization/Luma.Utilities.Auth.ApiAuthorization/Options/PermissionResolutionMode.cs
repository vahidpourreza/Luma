namespace Luma.Utilities.Auth.ApiAuthorization.Options;

public enum PermissionResolutionMode
{
    Internal = 1, // self-check (DB/query dispatcher)
    Remote = 2    // Other services via HTTP to  Permission service
}

