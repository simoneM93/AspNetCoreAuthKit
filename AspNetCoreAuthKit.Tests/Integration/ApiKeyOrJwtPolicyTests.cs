using AspNetCoreAuthKit.ApiKey.Extensions;
using AspNetCoreAuthKit.Authorization.Extensions;
using AspNetCoreAuthKit.Authorization.Policies;
using AspNetCoreAuthKit.Common.Extensions;
using AspNetCoreAuthKit.JWT.Extensions;
using AspNetCoreAuthKit.JWT.Interfaces;
using AspNetCoreAuthKit.JWT.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net;
using System.Net.Http.Headers;

namespace AspNetCoreAuthKit.Tests.Integration
{
    public class ApiKeyOrJwtPolicyTests
    {
        private const string ApiKey = "valid-key-123";

        private static void ConfigureJwt(JwtAuthOptions jwt)
            => jwt.SecretKey = "super-secret-key-long-enough-for-hmac-256!";

        private static void Register(IServiceCollection services, bool jwt, bool apiKey, bool singleModules)
        {
            if (singleModules)
            {
                // Authorization first: the result must not depend on registration order.
                services.AddAuthKitAuthorization();
                if (jwt) services.AddSimpleJwtBearer(ConfigureJwt);
                if (apiKey) services.AddApiKeyAuthentication(key => key.ValidKeys = [ApiKey]);
                return;
            }

            services.AddAuthKit(opt =>
            {
                if (jwt) opt.UseJwt(ConfigureJwt);
                if (apiKey) opt.UseApiKey(key => key.ValidKeys = [ApiKey]);
            });
        }

        [Theory]
        [InlineData(true, false, false)]
        [InlineData(false, true, false)]
        [InlineData(true, true, false)]
        [InlineData(true, false, true)]
        [InlineData(false, true, true)]
        [InlineData(true, true, true)]
        public async Task ApiKeyOrJwt_ShouldAccept_OnlyRegisteredSchemes(bool jwt, bool apiKey, bool singleModules)
        {
            using var host = await new HostBuilder()
                .ConfigureWebHost(web =>
                {
                    web.UseTestServer();
                    web.ConfigureServices(services =>
                    {
                        services.AddRouting();
                        Register(services, jwt, apiKey, singleModules);
                    });
                    web.Configure(app =>
                    {
                        app.UseRouting();
                        app.UseAuthentication();
                        app.UseAuthorization();
                        app.UseEndpoints(e => e.MapGet("/", () => "OK")
                            .RequireAuthorization(CommonPolicies.ApiKeyOrJwt));
                    });
                })
                .StartAsync();
            var client = host.GetTestClient();

            (await client.GetAsync("/")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var withKey = new HttpRequestMessage(HttpMethod.Get, "/");
            withKey.Headers.Add("X-Api-Key", ApiKey);
            (await client.SendAsync(withKey)).StatusCode.Should()
                .Be(apiKey ? HttpStatusCode.OK : HttpStatusCode.Unauthorized);

            if (jwt)
            {
                var token = host.Services.GetRequiredService<IJwtTokenService>()
                    .GenerateToken(new TokenRequest { Subject = "user-123" });
                var withJwt = new HttpRequestMessage(HttpMethod.Get, "/");
                withJwt.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
                (await client.SendAsync(withJwt)).StatusCode.Should().Be(HttpStatusCode.OK);
            }
        }
    }
}
