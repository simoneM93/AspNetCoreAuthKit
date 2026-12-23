using AspNetCoreAuthKit.Tokens.Models;

namespace AspNetCoreAuthKit.Tokens.Interfaces
{
    public interface IRefreshTokenStore
    {
        Task SaveAsync(string token, RefreshTokenEntry entry, CancellationToken ct = default);

        Task<RefreshTokenEntry?> GetAsync(string token, CancellationToken ct = default);

        Task RevokeAsync(string token, CancellationToken ct = default);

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
