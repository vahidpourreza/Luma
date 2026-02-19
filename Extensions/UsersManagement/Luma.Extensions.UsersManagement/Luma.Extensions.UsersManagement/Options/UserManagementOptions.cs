namespace Luma.Extensions.UsersManagement.Options;

public sealed class UserManagementOptions
{
    public string DefaultUserId { get; set; } = "1";
    public string DefaultUserAgent { get; set; } = "Unknown";
    public string DefaultUserIp { get; set; } = "0.0.0.0";
    public string DefaultUsername { get; set; } = "UnknownUserName";
    public string DefaultFirstName { get; set; } = "UnknownFirstName";
    public string DefaultLastName { get; set; } = "UnknownLastName";

    // Defaults for new custom claims
    public string DefaultMobile { get; set; } = "UnknownMobile";
    public string DefaultEmail { get; set; } = "UnknownEmail";
    public string DefaultCompanyId { get; set; } = "UnknownCompanyId";
    public string DefaultCompanyName { get; set; } = "UnknownCompanyName";
    public string DefaultBrokerName { get; set; } = "UnknownBrokerName";
    public string DefaultBrokerId { get; set; } = "UnknownBrokerId";
    public string DefaultFullName { get; set; } = "UnknownFullName";
}
