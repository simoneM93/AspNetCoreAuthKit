using AspNetCoreAuthKit.Tokens.Interfaces;
using AspNetCoreAuthKit.Tokens.Models;
using System.Collections.Concurrent;

namespace AspNetCoreAuthKit.Tokens
{
    public class InMemoryRefreshTokenStore : IRefreshTokenStore
    {
        private readonly ConcurrentDictionary<string, RefreshTokenEntry> _store = new();

        public Task SaveAsync(string token, RefreshTokenEntry entry, CancellationToken ct = default)
        {
            _store[token] = entry;
            return Task.CompletedTask;
        }

        public Task<RefreshTokenEntry?> GetAsync(string token, CancellationToken ct = default)
        {
            _store.TryGetValue(token, out var entry);

            if (entry is not null && entry.IsExpired)
            {
                _store.TryRemove(token, out _);
                return Task.FromResult<RefreshTokenEntry?>(null);
            }

            return Task.FromResult(entry);
        }

        public Task RevokeAsync(string token, CancellationToken ct = default)
        {
            TryRevoke(token);
            return Task.CompletedTask;
        }

        public Task RevokeAllAsync(string subject, CancellationToken ct = default)
        {
            foreach (var (key, entry) in _store)
            {
                if (entry.Subject == subject)
                    TryRevoke(key);
            }

            return Task.CompletedTask;
        }

        public Task<bool> TryConsumeAsync(string token, CancellationToken ct = default)
            => Task.FromResult(TryRevoke(token));

        // Compare-and-swap: only one concurrent caller can revoke a valid token.
        private bool TryRevoke(string token)
        {
            while (_store.TryGetValue(token, out var entry))
            {
                if (!entry.IsValid)
                    return false;

                if (_store.TryUpdate(token, entry with { IsRevoked = true }, entry))
                    return true;
            }

            return false;
        }
    }
}
