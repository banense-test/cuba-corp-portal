using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace CubaCorpPortal.Authentication;

/// <summary>
/// The OIDC client settings of CON-003. Keycloak is operated by Infrastructure and the client
/// is already registered there; its authority, client id and secret are configuration.
/// </summary>
public sealed record OidcOptions
{
    public string Authority { get; init; } = string.Empty;
    public string ClientId { get; init; } = string.Empty;
    public string ClientSecret { get; init; } = string.Empty;
    public string[] Scopes { get; init; } = { "openid", "profile", "email", "groups" };
    public bool RequireHttpsMetadata { get; init; } = true;
}

/// <summary>
/// CON-003, CON-011: the portal is an OpenID Connect client of the existing Keycloak. The
/// authenticated session is the precondition of every use case, so the claim names the actor
/// and the HR AD group level are read from the token Keycloak issues.
/// </summary>
public static class PortalAuthenticationExtensions
{
    public static IServiceCollection AddPortalAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var oidc = new OidcOptions();
        configuration.GetSection("Authentication:Oidc").Bind(oidc);

        if (string.IsNullOrWhiteSpace(oidc.Authority) || string.IsNullOrWhiteSpace(oidc.ClientId))
            throw new InvalidOperationException(
                "Authentication:Oidc:Authority and Authentication:Oidc:ClientId are required: the portal is an OIDC " +
                "client of the Keycloak Infrastructure operates (CON-003).");

        services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            })
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            {
                options.Cookie.Name = "cubacorp.portal.session";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
            })
            .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
            {
                options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.Authority = oidc.Authority;
                options.ClientId = oidc.ClientId;
                options.ClientSecret = string.IsNullOrWhiteSpace(oidc.ClientSecret) ? null : oidc.ClientSecret;
                options.RequireHttpsMetadata = oidc.RequireHttpsMetadata;
                options.ResponseType = "code";
                options.UsePkce = true;
                options.CallbackPath = "/signin-oidc";
                options.SignedOutCallbackPath = "/signout-callback-oidc";
                options.SaveTokens = false;

                // CON-008, CON-011: SessionClaimsOptions reads preferred_username and groups.
                // Those are the names Keycloak writes, so the inbound claim map is off and the
                // claims arrive unchanged instead of being renamed to WS-Federation URIs.
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    NameClaimType = "preferred_username",
                    RoleClaimType = "groups"
                };

                options.Scope.Clear();
                foreach (var scope in oidc.Scopes)
                    options.Scope.Add(scope);
            });

        return services;
    }
}
