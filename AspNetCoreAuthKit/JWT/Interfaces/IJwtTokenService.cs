using AspNetCoreAuthKit.JWT.Models;
using System.Security.Claims;

namespace AspNetCoreAuthKit.JWT.Interfaces
{
    /// <summary>Creates and validates JWTs.</summary>
    public interface IJwtTokenService
    {
        /// <summary>Creates an access token and a refresh token. The refresh token is not saved to the store.</summary>
        TokenResult GenerateToken(TokenRequest request);
        /// <summary>Returns the user of a token, or <c>null</c> if it is not valid.</summary>
        ClaimsPrincipal? ValidateToken(string token);
        /// <summary>Returns a cryptographically secure random token.</summary>
        string GenerateRefreshToken();

        /// <summary>Like <see cref="ValidateToken"/>, but also accepts expired tokens.</summary>
        ClaimsPrincipal? ValidateTokenIgnoreExpiry(string token);
    }
}
