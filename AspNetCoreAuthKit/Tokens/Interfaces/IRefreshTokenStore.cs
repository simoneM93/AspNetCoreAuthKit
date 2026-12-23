using AspNetCoreAuthKit.Tokens.Models;

namespace AspNetCoreAuthKit.Tokens.Interfaces
{
    /// <summary>Storage of refresh tokens.</summary>
    public interface IRefreshTokenStore
    {
        /// <summary>Saves a token.</summary>
        Task SaveAsync(string token, RefreshTokenEntry entry, CancellationToken ct = default);

        /// <summary>Returns a token, or <c>null</c> if it is unknown or expired.</summary>
        Task<RefreshTokenEntry?> GetAsync(string token, CancellationToken ct = default);

        /// <summary>Revokes a token, if it exists.</summary>
        Task RevokeAsync(string token, CancellationToken ct = default);

        /// <summary>Revokes all the tokens of a user.</summary>
        Task RevokeAllAsync(string subject, CancellationToken ct = default);

        /// <summary>
        /// Revokes the token and returns <c>true</c> only if it was still valid. Used by token rotation.
        /// </summary>
        /// <remarks>
        /// The default implementation is not atomic: two concurrent calls may both return <c>true</c>.
        /// Custom stores should override it with an atomic operation, such as a conditional UPDATE.
        /// </remarks>
        async Task<bool> TryConsumeAsync(string token, CancellationToken ct = default)
        {
            var entry = await GetAsync(token, ct);
            if (entry is not { IsValid: true })
                return false;

            await RevokeAsync(token, ct);
            return true;
        }
    }
}
