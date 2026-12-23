using AspNetCoreAuthKit.Authorization.Claims;
using AspNetCoreAuthKit.Authorization.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace AspNetCoreAuthKit.Authorization.Policies
{
    /// <summary>Names of the built-in policies.</summary>
    public static class CommonPolicies
    {
        /// <summary>Requires the administrator role.</summary>
        public const string AdminOnly = "AuthKit_AdminOnly";
        /// <summary>Requires any authenticated user.</summary>
        public const string AuthenticatedUser = "AuthKit_AuthenticatedUser";
        /// <summary>Accepts a JWT or an API key, among the registered schemes.</summary>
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
