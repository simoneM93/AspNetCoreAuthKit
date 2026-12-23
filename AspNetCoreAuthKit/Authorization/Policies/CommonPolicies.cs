using AspNetCoreAuthKit.Authorization.Claims;
using AspNetCoreAuthKit.Authorization.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace AspNetCoreAuthKit.Authorization.Policies
{
    public static class CommonPolicies
    {
        public const string AdminOnly = "AuthKit_AdminOnly";
        public const string AuthenticatedUser = "AuthKit_AuthenticatedUser";
        public const string ApiKeyOrJwt = "AuthKit_ApiKeyOrJwt";

        internal static void Register(
            AuthorizationOptions options,
            AuthKitAuthorizationOptions authKitOpts,
            AuthenticationOptions authenticationOpts)
        {
            string[] schemes = [authKitOpts.JwtScheme, authKitOpts.ApiKeyScheme];

            // Authenticating with a scheme that is not registered throws at request time.
            var registeredSchemes = schemes.Where(authenticationOpts.SchemeMap.ContainsKey).ToArray();
            if (registeredSchemes.Length > 0)
                schemes = registeredSchemes;

            options.AddPolicy(AuthenticatedUser, policy =>
                policy.RequireAuthenticatedUser());

            options.AddPolicy(AdminOnly, policy =>
                policy.RequireAuthenticatedUser()
                      .RequireClaimOrMapped(authKitOpts.RoleClaimType, authKitOpts.AdminRoleValue));

            options.AddPolicy(ApiKeyOrJwt, policy =>
                policy
                    .AddAuthenticationSchemes(schemes)
                    .RequireAuthenticatedUser());
        }
    }
}
