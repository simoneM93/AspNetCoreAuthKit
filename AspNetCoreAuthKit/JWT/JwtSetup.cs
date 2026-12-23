using AspNetCoreAuthKit.JWT.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace AspNetCoreAuthKit.JWT
{
    /// <summary>JWT configuration shared by <c>AddAuthKit</c> and <c>AddSimpleJwtBearer</c>.</summary>
    internal static class JwtSetup
    {
        // Microsoft.IdentityModel cannot sign with shorter keys.
        private static int GetMinimumKeyBytes(string algorithm) => algorithm switch
        {
            SecurityAlgorithms.HmacSha256 or SecurityAlgorithms.HmacSha256Signature => 32,
            SecurityAlgorithms.HmacSha384 or SecurityAlgorithms.HmacSha384Signature => 48,
            SecurityAlgorithms.HmacSha512 or SecurityAlgorithms.HmacSha512Signature => 64,
            _ => 0
        };

        internal static OptionsBuilder<JwtAuthOptions> ValidateSecretKeyOnStart(
            this OptionsBuilder<JwtAuthOptions> builder)
        {
            return builder
                .Validate(
                    o => !string.IsNullOrWhiteSpace(o.SecretKey),
                    "JwtAuthOptions.SecretKey is required and cannot be empty.")
                .Validate(
                    o => string.IsNullOrWhiteSpace(o.SecretKey) ||
                         Encoding.UTF8.GetByteCount(o.SecretKey) >= GetMinimumKeyBytes(o.Algorithm),
                    "JwtAuthOptions.SecretKey is too short for the algorithm: HS256 needs 32 bytes, HS384 48, HS512 64.")
                .ValidateOnStart();
        }

        internal static void ConfigureBearer(JwtBearerOptions bearer, JwtAuthOptions options)
        {
            bearer.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(options.SecretKey)),
                ValidateIssuer = !string.IsNullOrEmpty(options.Issuer),
                ValidIssuer = options.Issuer,
                ValidateAudience = !string.IsNullOrEmpty(options.Audience),
                ValidAudience = options.Audience,
                ValidateLifetime = true,
                ClockSkew = options.ClockSkew
            };

            // When true, the framework default is left alone: it may have been changed globally.
            if (!options.MapInboundClaims)
            {
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters.RoleClaimType = "role";
            }
        }
    }
}
