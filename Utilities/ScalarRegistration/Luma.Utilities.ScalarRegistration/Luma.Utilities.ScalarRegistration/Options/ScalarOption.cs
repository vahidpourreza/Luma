namespace Luma.Utilities.ScalarRegistration.Options;

public class ScalarOption
{
    public bool Enabled { get; set; } = true;
    public string Name { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Version { get; set; } = default!;
    public string Description { get; set; } = string.Empty;
    public string Layout { get; set; } = string.Empty;
    public string Theme { get; set; } = string.Empty;
    public string EndpointPrefix { get; set; } = string.Empty;
    public OAuth2Option OAuth2 { get; set; } = new();
}

public sealed class OAuth2Option
{
    public bool Enabled { get; set; }
    public string SchemeName { get; set; } = "OAuth2";
    public string[] PreferredSecuritySchemes { get; set; } = Array.Empty<string>();
    public string[] DefaultScopes { get; set; } = Array.Empty<string>();
    public bool EnablePersistentAuthentication { get; set; }
    public AuthorizationCodeFlowOption AuthorizationCode { get; set; } = new();
    public ClientCredentialsFlowOption ClientCredentials { get; set; } = new();
}

public sealed class AuthorizationCodeFlowOption
{
    public bool Enabled { get; set; }
    public string ClientId { get; set; } = string.Empty;
    public string[] SelectedScopes { get; set; } = Array.Empty<string>();
    public string AuthorizationUrl { get; set; } = string.Empty;
    public string TokenUrl { get; set; } = string.Empty;
    public Dictionary<string, string> Scopes { get; set; } = new();
}

public sealed class ClientCredentialsFlowOption
{
    public bool Enabled { get; set; }
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string[] SelectedScopes { get; set; } = Array.Empty<string>();
    public string TokenUrl { get; set; } = string.Empty;
    public Dictionary<string, string> Scopes { get; set; } = new();
}
