using AspNetCoreAuthKit.Authorization.Claims;
using AspNetCoreAuthKit.Authorization.Models;
using AspNetCoreAuthKit.Authorization.Policies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AspNetCoreAuthKit.Authorization.Extensions
{
    /// <summary>Registration of the authorization module.</summary>
    public static class AuthorizationExtensions
    {
        /// <summary>Adds <see cref="CommonPolicies"/> and support for <see cref="RequireClaimAttribute"/>.</summary>
        public static IServiceCollection AddAuthKitAuthorization(
            this IServiceCollection services,
            Action<AuthKitAuthorizationOptions>? configure = null)
        {
            var opts = new AuthKitAuthorizationOptions();
            configure?.Invoke(opts);
            services.AddSingleton(opts);

            // Registra il provider dinamico per [RequireClaim]
            services.AddSingleton<IAuthorizationPolicyProvider, DynamicClaimPolicyProvider>();

            services.AddAuthorization();
            services.AddOptions<AuthorizationOptions>()
                .Configure<IOptions<AuthenticationOptions>>((authOpts, authentication) =>
                    CommonPolicies.Register(authOpts, opts, authentication.Value));

            return services;
        }
    }
}
