using AspNetCoreAuthKit.ApiKey.Constants;
using AspNetCoreAuthKit.ApiKey.Handlers;
using AspNetCoreAuthKit.ApiKey.Models;
using Microsoft.Extensions.DependencyInjection;

namespace AspNetCoreAuthKit.ApiKey.Extensions
{
    /// <summary>Registration of API Key authentication.</summary>
    public static class ApiKeyExtensions
    {
        /// <summary>Adds API Key authentication and makes it the default scheme.</summary>
        public static IServiceCollection AddApiKeyAuthentication(
            this IServiceCollection services,
            Action<ApiKeyOptions> configure)
        {
            services.Configure(configure);

            services
                .AddAuthentication(ApiKeyConstants.AuthenticationScheme)
                .AddScheme<ApiKeyAuthSchemeOptions, ApiKeyAuthHandler>(
                    ApiKeyConstants.AuthenticationScheme,
                    _ => { }
                );

            return services;
        }
    }
}
