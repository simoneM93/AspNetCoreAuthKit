using AspNetCoreAuthKit.Tokens.Interfaces;
using AspNetCoreAuthKit.Tokens.Models;
using System.Collections.Concurrent;

namespace AspNetCoreAuthKit.Tokens
{
    /// <summary>Keeps refresh tokens in memory: they are lost on restart and not shared between instances.</summary>
    public class InMemoryRefreshTokenStore : IRefreshTokenStore
    {
        private readonly ConcurrentDictionary<string, RefreshTokenEntry> _store = new();
        private readonly long _cleanupIntervalMs;
        private long _lastCleanup = Environment.TickCount64;

        /// <summary>Creates an empty store.</summary>
        public InMemoryRefreshTokenStore() : this(TimeSpan.FromMinutes(5)) { }

        internal InMemoryRefreshTokenStore(TimeSpan cleanupInterval)
        {
            _cleanupIntervalMs = (long)cleanupInterval.TotalMilliseconds;
        }

        internal int Count => _store.Count;

        /// <inheritdoc />
        public Task SaveAsync(string token, RefreshTokenEntry entry, CancellationToken ct = default)
        {
            RemoveExpiredEntries();
            _store[token] = entry;
            return Task.CompletedTask;
        }

        /// <inheritdoc />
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

        /// <inheritdoc />
        public Task RevokeAsync(string token, CancellationToken ct = default)
        {
            TryRevoke(token);
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task RevokeAllAsync(string subject, CancellationToken ct = default)
        {
            foreach (var (key, entry) in _store)
            {
                if (entry.Subject == subject)
                    TryRevoke(key);
            }

            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task<bool> TryConsumeAsync(string token, CancellationToken ct = default)
            => Task.FromResult(TryRevoke(token));

        private void RemoveExpiredEntries()
        {
            var now = Environment.TickCount64;
            var last = Interlocked.Read(ref _lastCleanup);

            // Only one caller per interval does the scan.
            if (now - last < _cleanupIntervalMs ||
                Interlocked.CompareExchange(ref _lastCleanup, now, last) != last)
                return;

            foreach (var item in _store)
            {
                if (item.Value.IsExpired)
                    _store.TryRemove(item);
            }
        }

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
