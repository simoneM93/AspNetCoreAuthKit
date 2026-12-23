using Microsoft.AspNetCore.Authorization;

namespace AspNetCoreAuthKit.Authorization.Claims
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequireClaimAttribute : AuthorizeAttribute
    {
        public RequireClaimAttribute(string claimType, params string[] allowedValues)
        {
            Policy = BuildPolicyName(claimType, allowedValues);
        }

        public static string BuildPolicyName(string claimType, string[] allowedValues)
        {
            return ClaimPolicyName.Build(claimType, allowedValues);
        }
    }
}
