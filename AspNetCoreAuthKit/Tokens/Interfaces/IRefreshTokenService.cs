using AspNetCoreAuthKit.JWT.Models;

namespace AspNetCoreAuthKit.Tokens.Interfaces
{
    /// <summary>Refreshes and revokes tokens.</summary>
    public interface IRefreshTokenService
    {
        /// <summary>Consumes the refresh token and returns a new pair. Throws <c>RefreshTokenException</c> if refused.</summary>
        Task<TokenResult> RefreshAsync(string expiredAccessToken, string refreshToken, CancellationToken ct = default);
        /// <summary>Revokes one refresh token.</summary>
        Task RevokeAsync(string refreshToken, CancellationToken ct = default);
        /// <summary>Revokes all the refresh tokens of a user.</summary>
        Task RevokeAllAsync(string subject, CancellationToken ct = default);
    }
}
