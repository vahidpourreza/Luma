using Luma.Utilities.ScalarRegistration.Options;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;

namespace Luma.Extensions.DependencyInjection;

public static class ScalarServiceCollectionExtensions
{
    public static IServiceCollection AddLumaScalar(this IServiceCollection services, IConfiguration configuration, string sectionName)
        => services.AddLumaScalar(configuration.GetSection(sectionName));

    public static IServiceCollection AddLumaScalar(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ScalarOption>(configuration);
        var option = configuration.Get<ScalarOption>() ?? new();

        return services.AddService(option);
    }

    public static IServiceCollection AddLumaScalar(this IServiceCollection services, Action<ScalarOption> action)
    {
        services.Configure(action);
        var option = new ScalarOption();
        action.Invoke(option);

        return services.AddService(option);
    }

    private static IServiceCollection AddService(this IServiceCollection services, ScalarOption option)
    {
        if (option.Enabled)
        {
            services.AddOpenApi(openApi =>
            {
                if (!option.OAuth2.Enabled)
                {
                    return;
                }

                openApi.AddDocumentTransformer((document, _, _) =>
                {
                    var oauth = option.OAuth2;
                    var schemeName = string.IsNullOrWhiteSpace(oauth.SchemeName) ? "OAuth2" : oauth.SchemeName;

                    var flows = new OpenApiOAuthFlows();
                    var hasFlow = false;

                    if (oauth.AuthorizationCode.Enabled
                        && !string.IsNullOrWhiteSpace(oauth.AuthorizationCode.AuthorizationUrl)
                        && !string.IsNullOrWhiteSpace(oauth.AuthorizationCode.TokenUrl))
                    {
                        flows.AuthorizationCode = new OpenApiOAuthFlow
                        {
                            AuthorizationUrl = new Uri(oauth.AuthorizationCode.AuthorizationUrl),
                            TokenUrl = new Uri(oauth.AuthorizationCode.TokenUrl),
                            Scopes = oauth.AuthorizationCode.Scopes
                        };
                        hasFlow = true;
                    }

                    if (oauth.ClientCredentials.Enabled
                        && !string.IsNullOrWhiteSpace(oauth.ClientCredentials.TokenUrl))
                    {
                        flows.ClientCredentials = new OpenApiOAuthFlow
                        {
                            TokenUrl = new Uri(oauth.ClientCredentials.TokenUrl),
                            Scopes = oauth.ClientCredentials.Scopes
                        };
                        hasFlow = true;
                    }

                    if (!hasFlow)
                    {
                        return Task.CompletedTask;
                    }

                    document.Components ??= new OpenApiComponents();
                    document.Components.SecuritySchemes ??= new Dictionary<string, OpenApiSecurityScheme>();
                    document.Components.SecuritySchemes[schemeName] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.OAuth2,
                        Flows = flows
                    };

                    var scopeSet = new HashSet<string>(StringComparer.Ordinal);
                    if (oauth.AuthorizationCode.Enabled)
                    {
                        foreach (var scope in oauth.AuthorizationCode.Scopes.Keys)
                        {
                            scopeSet.Add(scope);
                        }
                    }
                    if (oauth.ClientCredentials.Enabled)
                    {
                        foreach (var scope in oauth.ClientCredentials.Scopes.Keys)
                        {
                            scopeSet.Add(scope);
                        }
                    }

                    document.SecurityRequirements ??= new List<OpenApiSecurityRequirement>();
                    document.SecurityRequirements.Add(new OpenApiSecurityRequirement
                    {
                        [
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = schemeName
                                }
                            }
                        ] = scopeSet.ToList()
                    });

                    return Task.CompletedTask;
                });
            });
        }

        return services;
    }


    public static void UseLumaScalar(this WebApplication app)
    {
        var option = app.Services.GetRequiredService<IOptions<ScalarOption>>().Value;
        if (option.Enabled)
        {
            app.MapOpenApi();

            app.MapScalarApiReference(endpointPrefix: option.EndpointPrefix, O =>
            {
                O.Layout = Enum.Parse<ScalarLayout>(option.Layout);
                O.Theme = Enum.Parse<ScalarTheme>(option.Theme);
                O.DarkMode = true;
                O.Title = option.Title;
                O.HiddenClients = true;

                // O.DefaultHttpClient = new KeyValuePair<ScalarTarget, ScalarClient>(ScalarTarget.CSharp, ScalarClient.HttpClient);

                var oauth = option.OAuth2;
                if (oauth.Enabled)
                {
                    var schemeName = string.IsNullOrWhiteSpace(oauth.SchemeName) ? "OAuth2" : oauth.SchemeName;

                    if (oauth.PreferredSecuritySchemes.Length > 0)
                    {
                        O.AddPreferredSecuritySchemes(oauth.PreferredSecuritySchemes);
                    }
                    else
                    {
                        O.AddPreferredSecuritySchemes(schemeName);
                    }

                    if (oauth.DefaultScopes.Length > 0)
                    {
                        O.AddDefaultScopes(schemeName, oauth.DefaultScopes);
                    }

                    if (oauth.EnablePersistentAuthentication)
                    {
                        O.EnablePersistentAuthentication();
                    }

                    if (oauth.AuthorizationCode.Enabled)
                    {
                        O.AddAuthorizationCodeFlow(schemeName, flow =>
                        {
                            if (!string.IsNullOrWhiteSpace(oauth.AuthorizationCode.ClientId))
                            {
                                flow.ClientId = oauth.AuthorizationCode.ClientId;
                            }

                            if (oauth.AuthorizationCode.SelectedScopes.Length > 0)
                            {
                                flow.SelectedScopes = oauth.AuthorizationCode.SelectedScopes;
                            }
                        });
                    }

                    if (oauth.ClientCredentials.Enabled)
                    {
                        O.AddClientCredentialsFlow(schemeName, flow =>
                        {
                            if (!string.IsNullOrWhiteSpace(oauth.ClientCredentials.ClientId))
                            {
                                flow.ClientId = oauth.ClientCredentials.ClientId;
                            }

                            if (!string.IsNullOrWhiteSpace(oauth.ClientCredentials.ClientSecret))
                            {
                                flow.ClientSecret = oauth.ClientCredentials.ClientSecret;
                            }

                            if (oauth.ClientCredentials.SelectedScopes.Length > 0)
                            {
                                flow.SelectedScopes = oauth.ClientCredentials.SelectedScopes;
                            }
                        });
                    }
                }
            });
        }
    }

}
