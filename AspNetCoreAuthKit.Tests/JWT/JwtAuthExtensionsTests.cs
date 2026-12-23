using AspNetCoreAuthKit.JWT.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AspNetCoreAuthKit.Tests.JWT
{
    public class JwtAuthExtensionsTests
    {
        [Theory]
        [InlineData(null, 30)]
        [InlineData(0, 0)]
        [InlineData(120, 120)]
        public void AddSimpleJwtBearer_ShouldUse_ConfiguredClockSkew(int? configuredSeconds, int expectedSeconds)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSimpleJwtBearer(jwt =>
            {
                jwt.SecretKey = "super-secret-key-long-enough-for-hmac-256!";
                if (configuredSeconds is not null)
                    jwt.ClockSkew = TimeSpan.FromSeconds(configuredSeconds.Value);
            });

            using var provider = services.BuildServiceProvider();
            var bearer = provider.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
                .Get(JwtBearerDefaults.AuthenticationScheme);

            bearer.TokenValidationParameters.ClockSkew.Should().Be(TimeSpan.FromSeconds(expectedSeconds));
        }
    }
}
