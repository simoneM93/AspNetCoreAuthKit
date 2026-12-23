using Microsoft.IdentityModel.Tokens;

namespace AspNetCoreAuthKit.JWT.Models
{
    /// <summary>Settings of JWT authentication.</summary>
    public class JwtAuthOptions
    {
        /// <summary>Signing key: at least 32 bytes for HS256, 48 for HS384, 64 for HS512. Validated at startup.</summary>
        public string SecretKey { get; set; } = string.Empty;
        /// <summary>Token issuer. Not validated when empty.</summary>
        public string Issuer { get; set; } = string.Empty;
        /// <summary>Token audience. Not validated when empty.</summary>
        public string Audience { get; set; } = string.Empty;
        /// <summary>Access token lifetime. Default: 1 hour.</summary>
        public TimeSpan AccessTokenExpiry { get; set; } = TimeSpan.FromHours(1);
        /// <summary>Lifetime of the refresh tokens issued by rotation. Default: 7 days.</summary>
        public TimeSpan RefreshTokenExpiry { get; set; } = TimeSpan.FromDays(7);
        /// <summary>HMAC signing algorithm. Default: HS256.</summary>
        public string Algorithm { get; set; } = SecurityAlgorithms.HmacSha256;
        /// <summary>Clock difference tolerated when validating the lifetime. Default: 30 seconds.</summary>
        public TimeSpan ClockSkew { get; set; } = TimeSpan.FromSeconds(30);
        /// <summary>Whether the framework renames short JWT claims, such as <c>sub</c> and <c>role</c>, to the <see cref="System.Security.Claims.ClaimTypes"/> names. Set it to <c>false</c> to keep the original names. Default: <c>true</c>.</summary>
        public bool MapInboundClaims { get; set; } = true;
    }
}
