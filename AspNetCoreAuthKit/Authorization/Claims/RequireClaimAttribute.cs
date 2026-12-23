using Microsoft.AspNetCore.Authorization;

namespace AspNetCoreAuthKit.Authorization.Claims
{
    /// <summary>Requires an authenticated user with the given claim.</summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequireClaimAttribute : AuthorizeAttribute
    {
        /// <summary>Accepts any of <paramref name="allowedValues"/>, or any value if none is given.</summary>
        public RequireClaimAttribute(string claimType, params string[] allowedValues)
        {
            Policy = BuildPolicyName(claimType, allowedValues);
        }

        /// <summary>Returns the policy name for a claim requirement, for example for <c>RequireAuthorization</c>.</summary>
        public static string BuildPolicyName(string claimType, string[] allowedValues)
        {
            return ClaimPolicyName.Build(claimType, allowedValues);
        }
    }
}
