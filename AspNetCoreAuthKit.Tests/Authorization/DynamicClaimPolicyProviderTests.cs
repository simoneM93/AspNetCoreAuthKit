using AspNetCoreAuthKit.Authorization.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace AspNetCoreAuthKit.Tests.Authorization
{
    public class DynamicClaimPolicyProviderTests
    {
        private readonly DynamicClaimPolicyProvider _sut;

        public DynamicClaimPolicyProviderTests()
        {
            var options = Options.Create(new AuthorizationOptions());
            _sut = new DynamicClaimPolicyProvider(options);
        }

        [Fact]
        public async Task GetPolicyAsync_ShouldBuild_PolicyForClaimPrefix()
        {
            var policyName = RequireClaimAttribute.BuildPolicyName("role", ["admin"]);

            var policy = await _sut.GetPolicyAsync(policyName);

            policy.Should().NotBeNull();
            policy!.Requirements.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GetPolicyAsync_ShouldReturn_Null_ForUnknownPolicy()
        {
            var policy = await _sut.GetPolicyAsync("non-existent-policy");

            policy.Should().BeNull();
        }

        [Fact]
        public void BuildPolicyName_ShouldBe_Deterministic()
        {
            var name1 = RequireClaimAttribute.BuildPolicyName("role", ["admin", "moderator"]);
            var name2 = RequireClaimAttribute.BuildPolicyName("role", ["moderator", "admin"]);

            name1.Should().Be(name2);
        }

        [Theory]
        [InlineData("role", "__AuthKit_Claim__role__admin,moderator")]
        [InlineData("tenant_id", "__AuthKit_Claim__tenant_id__admin,moderator")]
        public void BuildPolicyName_ShouldKeep_1_0_Format(string claimType, string expected)
        {
            RequireClaimAttribute.BuildPolicyName(claimType, ["moderator", "admin"]).Should().Be(expected);
        }

        [Theory]
        // No values: the claim only has to be present
        [InlineData("dept", new string[0], "dept", "anything", true)]
        [InlineData("dept", new string[0], "other", "anything", false)]
        [InlineData("role", new string[0], ClaimTypes.Role, "anything", true)]
        // An explicit empty value is not the same as no values
        [InlineData("dept", new[] { "" }, "dept", "anything", false)]
        [InlineData("dept", new[] { "" }, "dept", "", true)]
        // Commas: literal match, plus the 1.0 behaviour of treating them as separators
        [InlineData("dept", new[] { "R,D" }, "dept", "R,D", true)]
        [InlineData("dept", new[] { "R,D" }, "dept", "R", true)]
        [InlineData("dept", new[] { "R,D" }, "dept", "X", false)]
        [InlineData("dept", new[] { "R", "D" }, "dept", "R,D", false)]
        // Underscores in the claim type
        [InlineData("my__dept", new[] { "x" }, "my__dept", "x", true)]
        [InlineData("my__dept", new[] { "x" }, "my", "dept__x", false)]
        [InlineData("dept_", new[] { "x" }, "dept_", "x", true)]
        [InlineData("a___", new[] { "x" }, "a___", "x", true)]
        [InlineData("_x", new[] { "_y__z" }, "_x", "_y__z", true)]
        // Text that looks like an escape sequence
        [InlineData("a%5Fb", new[] { "50%2C" }, "a%5Fb", "50%2C", true)]
        [InlineData("dept", new[] { "50%2C" }, "dept", "50,", false)]
        public async Task RequireClaim_ShouldEvaluate_ClaimTypeAndValues(
            string requiredType, string[] allowedValues, string claimType, string claimValue, bool expected)
        {
            var policy = await _sut.GetPolicyAsync(new RequireClaimAttribute(requiredType, allowedValues).Policy!);
            var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(claimType, claimValue)], "Test"));

            var context = new AuthorizationHandlerContext(policy!.Requirements, user, null);
            foreach (var handler in policy.Requirements.OfType<IAuthorizationHandler>())
                await handler.HandleAsync(context);

            context.HasSucceeded.Should().Be(expected);
        }
    }
}
