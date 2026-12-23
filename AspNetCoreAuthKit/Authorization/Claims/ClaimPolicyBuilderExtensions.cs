using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.JsonWebTokens;

namespace AspNetCoreAuthKit.Authorization.Claims
{
    internal static class ClaimPolicyBuilderExtensions
    {
        /// <summary>
        /// Like <c>RequireClaim</c>, but also accepts the claim type the JWT Bearer handler maps
        /// <paramref name="claimType"/> to (e.g. <c>role</c> becomes <c>ClaimTypes.Role</c>).
        /// With no <paramref name="allowedValues"/> the claim only has to be present.
        /// </summary>
        internal static AuthorizationPolicyBuilder RequireClaimOrMapped(
            this AuthorizationPolicyBuilder builder,
            string claimType,
            params string[] allowedValues)
        {
            if (!JsonWebTokenHandler.DefaultInboundClaimTypeMap.TryGetValue(claimType, out var mappedType))
                return builder.RequireClaim(claimType, allowedValues);

            // Same comparison rules as ClaimsAuthorizationRequirement.
            return builder.RequireAssertion(context => context.User.Claims.Any(c =>
                (string.Equals(c.Type, claimType, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(c.Type, mappedType, StringComparison.OrdinalIgnoreCase)) &&
                (allowedValues.Length == 0 || allowedValues.Contains(c.Value, StringComparer.Ordinal))));
        }
    }
}
