using AspNetCoreAuthKit.JWT.Models;
using AspNetCoreAuthKit.Tokens;
using AspNetCoreAuthKit.Tokens.Interfaces;
using AspNetCoreAuthKit.Tokens.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AspNetCoreAuthKit.JWT.Extensions
{
    /// <summary>Registration of refresh tokens.</summary>
    public static class RefreshTokenExtensions
    {
        /// <summary>Adds <see cref="IRefreshTokenService"/> and its store. Requires the JWT module.</summary>
        public static IServiceCollection AddRefreshTokens(
            this IServiceCollection services,
            Action<RefreshTokenStoreOptions>? configure = null)
        {
            var opts = new RefreshTokenStoreOptions();
            configure?.Invoke(opts);

            if (opts.CustomStore is not null)
                services.AddSingleton(typeof(IRefreshTokenStore), opts.CustomStore);
            else
                services.AddSingleton<IRefreshTokenStore, InMemoryRefreshTokenStore>();

            services.AddScoped<IRefreshTokenService, RefreshTokenService>();

            return services;
        }
    }
}
