using AspNetCoreAuthKit.JWT.Interfaces;
using AspNetCoreAuthKit.JWT.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;

namespace AspNetCoreAuthKit.JWT.Extensions
{
    /// <summary>Registration of JWT authentication.</summary>
    public static class JwtAuthExtensions
    {
        /// <summary>Adds JWT Bearer authentication and <see cref="IJwtTokenService"/>.</summary>
        public static IServiceCollection AddSimpleJwtBearer(
            this IServiceCollection services,
            Action<JwtAuthOptions> configure)
        {
            services.AddOptions<JwtAuthOptions>()
                .Configure(configure)
                .ValidateSecretKeyOnStart();
            services.AddSingleton<IJwtTokenService, JwtTokenService>();

            var options = new JwtAuthOptions();
            configure(options);

            services
                .AddAuthentication(auth =>
                {
                    auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(bearer => JwtSetup.ConfigureBearer(bearer, options));

            return services;
        }
    }
}
