using AspNetCoreAuthKit.Common.Extensions;
using AspNetCoreAuthKit.JWT;
using AspNetCoreAuthKit.JWT.Extensions;
using AspNetCoreAuthKit.JWT.Interfaces;
using AspNetCoreAuthKit.JWT.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace AspNetCoreAuthKit.Tests.JWT
{
    public class JwtOptionsTests
    {
        private const string Key = "super-secret-key-long-enough-for-hmac-256!";

        private static Task<IHost> StartHostAsync(bool simple, Action<JwtAuthOptions> configure)
            => new HostBuilder()
                .ConfigureWebHost(web =>
                {
                    web.UseTestServer();
                    web.ConfigureServices(services =>
                    {
                        if (simple)
                            services.AddSimpleJwtBearer(configure);
                        else
                            services.AddAuthKit(opt => opt.UseJwt(configure));
                    });
                    web.Configure(app =>
                    {
                        app.UseAuthentication();
                        app.Run(ctx => ctx.Response.WriteAsync(string.Join("|",
                            ctx.User.FindFirst("sub")?.Value,
                            ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                            ctx.User.IsInRole("admin"))));
                    });
                })
                .StartAsync();

        [Theory]
        [InlineData(true, SecurityAlgorithms.HmacSha256, 0)]
        [InlineData(true, SecurityAlgorithms.HmacSha256, 31)]
        [InlineData(false, SecurityAlgorithms.HmacSha256, 0)]
        [InlineData(false, SecurityAlgorithms.HmacSha256, 31)]
        [InlineData(false, SecurityAlgorithms.HmacSha384, 47)]
        [InlineData(false, SecurityAlgorithms.HmacSha512, 63)]
        public async Task Startup_ShouldFail_WhenSecretKeyIsUnusable(bool simple, string algorithm, int keyBytes)
        {
            var options = new JwtAuthOptions { SecretKey = new string('k', keyBytes), Algorithm = algorithm };

            // Only keys that could never create a token may be rejected.
            var generate = () => new JwtTokenService(Options.Create(options))
                .GenerateToken(new TokenRequest { Subject = "user-123" });
            generate.Should().Throw<ArgumentException>();

            var act = () => StartHostAsync(simple, jwt =>
            {
                jwt.SecretKey = options.SecretKey;
                jwt.Algorithm = algorithm;
            });

            await act.Should().ThrowAsync<OptionsValidationException>().WithMessage("*SecretKey*");
        }

        [Theory]
        [InlineData(SecurityAlgorithms.HmacSha256, 32)]
        [InlineData(SecurityAlgorithms.HmacSha384, 48)]
        [InlineData(SecurityAlgorithms.HmacSha512, 64)]
        public async Task ShortestKey_AcceptedByTheLibrary_ShouldKeepWorking(string algorithm, int keyBytes)
        {
            using var host = await StartHostAsync(false, jwt =>
            {
                jwt.SecretKey = new string('k', keyBytes);
                jwt.Algorithm = algorithm;
            });
            var service = host.Services.GetRequiredService<IJwtTokenService>();

            var token = service.GenerateToken(new TokenRequest { Subject = "user-123" });

            service.ValidateToken(token.AccessToken).Should().NotBeNull();
        }

        [Theory]
        [InlineData(true, null, "|user-123|True")]
        [InlineData(false, null, "|user-123|True")]
        [InlineData(true, false, "user-123||True")]
        [InlineData(false, false, "user-123||True")]
        public async Task MapInboundClaims_ShouldControl_ClaimNames(bool simple, bool? map, string expected)
        {
            void Configure(JwtAuthOptions jwt)
            {
                jwt.SecretKey = Key;
                if (map is not null)
                    jwt.MapInboundClaims = map.Value;
            }

            using var host = await StartHostAsync(simple, Configure);
            var token = new JwtTokenService(Options.Create(new JwtAuthOptions { SecretKey = Key }))
                .GenerateToken(new TokenRequest { Subject = "user-123", Claims = [new Claim("role", "admin")] });
            var request = new HttpRequestMessage(HttpMethod.Get, "/");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

            var response = await host.GetTestClient().SendAsync(request);

            (await response.Content.ReadAsStringAsync()).Should().Be(expected);
        }
    }
}
