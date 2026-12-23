using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace AspNetCoreAuthKit.Authorization.Claims
{
    /// <summary>Builds the policies of <see cref="RequireClaimAttribute"/> on demand. Other policies come from the default provider.</summary>
    public class DynamicClaimPolicyProvider : IAuthorizationPolicyProvider
    {
        private readonly DefaultAuthorizationPolicyProvider _fallback;

        /// <summary>Creates the provider.</summary>
        public DynamicClaimPolicyProvider(IOptions<AuthorizationOptions> options)
        {
            _fallback = new DefaultAuthorizationPolicyProvider(options);
        }

        /// <inheritdoc />
        public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
            => _fallback.GetDefaultPolicyAsync();

        /// <inheritdoc />
        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
            => _fallback.GetFallbackPolicyAsync();

        /// <inheritdoc />
        public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            if (!ClaimPolicyName.TryParse(policyName, out var claimType, out var allowedValues))
                return _fallback.GetPolicyAsync(policyName);

            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireClaimOrMapped(claimType, allowedValues)
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(policy);
        }
    }
}
