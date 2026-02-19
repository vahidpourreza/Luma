namespace Luma.Extensions.UsersManagement.Abstractions;
public interface IUserInfoService
{
    string GetUserAgent();
    string GetUserIp();
    string UserId();
    string GetFirstName();
    string GetLastName();
    string GetUsername();
    string? GetClaim(string claimType);
    bool IsCurrentUser(string userId);
    string UserIdOrDefault();
    string UserIdOrDefault(string defaultValue);

    // New methods for custom claims
    string GetMobile();
    string GetEmail();
    string GetTenantId();
    string GetTenantName();
    string GetCenterId();
    string GetCenterName();
    string GetBrokerName();
    string GetBrokerId();
    string GetFullName();
}





