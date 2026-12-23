using AspNetCoreAuthKit.Authorization.Claims;
using AspNetCoreAuthKit.Authorization.Policies;
using AspNetCoreAuthKit.Common.Extensions;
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
using System.Security.Claims;

namespace AspNetCoreAuthKit.Tests.Integration
{
    public class JwtPolicyIntegrationTests
    {
        private static async Task<IHost> StartHostAsync(string? roleClaimType = null)
        {
            return await new HostBuilder()
                .ConfigureWebHost(web =>
                {
                    web.UseTestServer();
                    web.ConfigureServices(services =>
                    {
                        services.AddRouting();
                        services.AddAuthKit(opt => opt
                            .UseJwt(jwt =>
                            {
                                jwt.SecretKey = "super-secret-key-long-enough-for-hmac-256!";
                                jwt.Issuer = "test-issuer";
                                jwt.Audience = "test-audience";
                            })
                            .UseAuthorization(authz =>
                            {
                                if (roleClaimType is not null)
                                    authz.RoleClaimType = roleClaimType;
                            }));
                    });
                    web.Configure(app =>
                    {
                        app.UseRouting();
                        app.UseAuthentication();
                        app.UseAuthorization();
                        app.UseEndpoints(endpoints =>
                        {
                            endpoints.MapGet("/admin", () => "OK")
                                .RequireAuthorization(CommonPolicies.AdminOnly);
                            endpoints.MapGet("/role", [RequireClaim("role", "admin", "moderator")] () => "OK");
                            endpoints.MapGet("/mapped-role", [RequireClaim(ClaimTypes.Role, "admin")] () => "OK");
                            endpoints.MapGet("/dept", [RequireClaim("dept", "it")] () => "OK");
                            endpoints.MapGet("/name-id", (ClaimsPrincipal user) =>
                                user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "missing");
                        });
                    });
                })
                .StartAsync();
        }

        private static async Task<HttpResponseMessage> GetAsync(IHost host, string path, params Claim[] claims)
        {
            var token = host.Services.GetRequiredService<IJwtTokenService>()
                .GenerateToken(new TokenRequest { Subject = "user-123", Claims = claims });

            var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
            return await host.GetTestClient().SendAsync(request);
        }

        [Theory]
        [InlineData("/admin", "role", "admin", HttpStatusCode.OK)]
        [InlineData("/admin", "role", "user", HttpStatusCode.Forbidden)]
        [InlineData("/admin", "dept", "admin", HttpStatusCode.Forbidden)]
        [InlineData("/role", "role", "moderator", HttpStatusCode.OK)]
        [InlineData("/role", "role", "user", HttpStatusCode.Forbidden)]
        [InlineData("/role", "role", "ADMIN", HttpStatusCode.Forbidden)]
        [InlineData("/mapped-role", "role", "admin", HttpStatusCode.OK)]
        [InlineData("/dept", "dept", "it", HttpStatusCode.OK)]
        [InlineData("/dept", "dept", "hr", HttpStatusCode.Forbidden)]
        public async Task Policy_ShouldEvaluate_JwtClaims(
            string path, string claimType, string claimValue, HttpStatusCode expected)
        {
            using var host = await StartHostAsync();

            var response = await GetAsync(host, path, new Claim(claimType, claimValue));

            response.StatusCode.Should().Be(expected);
        }

        [Fact]
        public async Task AdminOnly_ShouldKeepWorking_WithMappedRoleClaimType()
        {
            using var host = await StartHostAsync(ClaimTypes.Role);

            var response = await GetAsync(host, "/admin", new Claim("role", "admin"));

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task InboundClaimMapping_ShouldRemain_Enabled()
        {
            using var host = await StartHostAsync();

            var response = await GetAsync(host, "/name-id");

            (await response.Content.ReadAsStringAsync()).Should().Be("user-123");
        }
    }
}
