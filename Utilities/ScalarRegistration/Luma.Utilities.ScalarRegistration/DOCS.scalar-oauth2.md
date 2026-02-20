# Scalar OAuth2 (Duende IdentityServer) Setup

This document explains the OAuth2 changes added to `Luma.Utilities.ScalarRegistration`, and provides **matching** configuration examples for both:

1. The **Scalar + OpenAPI** setup (this project / sample app)
2. The **Duende IdentityServer** client registrations

The values are intentionally the same on both sides so you can copy/paste and then replace host names and secrets.

---

## What Changed

### 1) New OAuth2 options for Scalar
Added configuration models so OAuth2 flows can be configured from `appsettings.json`.

File:
`Utilities/ScalarRegistration/Luma.Utilities.ScalarRegistration/Luma.Utilities.ScalarRegistration/Options/ScalarOption.cs`

New options:
- `ScalarOption.OAuth2`
- `AuthorizationCodeFlowOption`
- `ClientCredentialsFlowOption`

These drive both Scalar UI behavior and OpenAPI security scheme generation.

### 2) OpenAPI security scheme + Scalar flow configuration
The library now:
- **Adds OAuth2 security schemes** to the OpenAPI document using the `Microsoft.AspNetCore.OpenApi` transformer.
- **Configures Scalar UI** to show Authorization Code and Client Credentials flows (if enabled).

File:
`Utilities/ScalarRegistration/Luma.Utilities.ScalarRegistration/Luma.Utilities.ScalarRegistration/Extensions/DependencyInjection/ScalarServiceCollectionExtensions.cs`

---

## Sample App Configuration (Scalar + OpenAPI)

Location:
`Utilities/ScalarRegistration/Luma.Utilities.ScalarRegistration/Luma.Utilities.ScalarRegistration.Sample/appsettings.json`

This is a complete sample `Scalar` section you can use. Make sure your Duende IdentityServer is configured with **matching** values.

```json
{
  "Scalar": {
    "Enabled": true,
    "Title": "My API",
    "Layout": "Classic",
    "Theme": "DeepSpace",
    "EndpointPrefix": "/",
    "OAuth2": {
      "Enabled": true,
      "SchemeName": "OAuth2",
      "PreferredSecuritySchemes": [ "OAuth2" ],
      "DefaultScopes": [ "api.read", "api.write" ],
      "EnablePersistentAuthentication": true,
      "AuthorizationCode": {
        "Enabled": true,
        "ClientId": "interactive-client-id",
        "AuthorizationUrl": "https://your-idp/connect/authorize",
        "TokenUrl": "https://your-idp/connect/token",
        "SelectedScopes": [ "api.read", "api.write" ],
        "Scopes": {
          "api.read": "Read access",
          "api.write": "Write access"
        }
      },
      "ClientCredentials": {
        "Enabled": true,
        "ClientId": "m2m-client-id",
        "ClientSecret": "m2m-client-secret",
        "TokenUrl": "https://your-idp/connect/token",
        "SelectedScopes": [ "api.read" ],
        "Scopes": {
          "api.read": "Read access"
        }
      }
    }
  }
}
```

---

## Duende IdentityServer Client Configuration

Add these clients in your IdentityServer host configuration.
**These values match the Scalar config above.**

```csharp
new Client
{
    ClientId = "interactive-client-id",
    ClientName = "Scalar UI",
    AllowedGrantTypes = GrantTypes.Code,
    RequirePkce = true,
    RequireClientSecret = false,
    RedirectUris = { "https://your-api-host/scalar/oauth2/callback" },
    PostLogoutRedirectUris = { "https://your-api-host/scalar/" },
    AllowedScopes = { "openid", "profile", "api.read", "api.write" },
    AllowOfflineAccess = true
},

new Client
{
    ClientId = "m2m-client-id",
    ClientName = "Scalar M2M",
    AllowedGrantTypes = GrantTypes.ClientCredentials,
    ClientSecrets = { new Secret("m2m-client-secret".Sha256()) },
    AllowedScopes = { "api.read" }
}
```

---

## Notes

- **Authorization Code** redirects users to the IdP login page.
- **Client Credentials** does not redirect (no user login).
- The **OpenAPI document** must include the OAuth2 security scheme (this library now adds it based on the same config).
- Replace `https://your-idp` and `https://your-api-host` with your real endpoints.

