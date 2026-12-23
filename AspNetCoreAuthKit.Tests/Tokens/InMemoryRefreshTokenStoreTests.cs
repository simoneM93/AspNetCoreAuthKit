using AspNetCoreAuthKit.Tokens;
using AspNetCoreAuthKit.Tokens.Interfaces;
using AspNetCoreAuthKit.Tokens.Models;
using FluentAssertions;

namespace AspNetCoreAuthKit.Tests.Tokens
{
    public class InMemoryRefreshTokenStoreTests
    {
        private readonly InMemoryRefreshTokenStore _sut = new();

        private static RefreshTokenEntry ValidEntry(string subject = "user-123") => new()
        {
            Subject = subject,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(7)
        };

        [Fact]
        public async Task SaveAndGet_ShouldReturn_StoredEntry()
        {
            var entry = ValidEntry();
            await _sut.SaveAsync("token-1", entry);

            var result = await _sut.GetAsync("token-1");

            result.Should().NotBeNull();
            result!.Subject.Should().Be("user-123");
        }

        [Fact]
        public async Task Get_ShouldReturn_Null_ForUnknownToken()
        {
            var result = await _sut.GetAsync("non-existent-token");

            result.Should().BeNull();
        }

        [Fact]
        public async Task Get_ShouldReturn_Null_ForExpiredToken()
        {
            var expiredEntry = new RefreshTokenEntry
            {
                Subject = "user-123",
                ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(-1)
            };
            await _sut.SaveAsync("expired-token", expiredEntry);

            var result = await _sut.GetAsync("expired-token");

            result.Should().BeNull();
        }

        [Fact]
        public async Task Revoke_ShouldInvalidate_Token()
        {
            await _sut.SaveAsync("token-1", ValidEntry());
            await _sut.RevokeAsync("token-1");

            var result = await _sut.GetAsync("token-1");

            result!.IsRevoked.Should().BeTrue();
            result.IsValid.Should().BeFalse();
        }

        [Fact]
        public async Task RevokeAll_ShouldInvalidate_AllTokensOfSubject()
        {
            await _sut.SaveAsync("token-1", ValidEntry("user-123"));
            await _sut.SaveAsync("token-2", ValidEntry("user-123"));
            await _sut.SaveAsync("token-3", ValidEntry("user-999"));

            await _sut.RevokeAllAsync("user-123");

            var t1 = await _sut.GetAsync("token-1");
            var t2 = await _sut.GetAsync("token-2");
            var t3 = await _sut.GetAsync("token-3");

            t1!.IsRevoked.Should().BeTrue();
            t2!.IsRevoked.Should().BeTrue();
            t3!.IsRevoked.Should().BeFalse();
        }

        [Fact]
        public async Task TryConsume_ShouldSucceed_OnlyOnce()
        {
            await _sut.SaveAsync("token-1", ValidEntry());

            (await _sut.TryConsumeAsync("token-1")).Should().BeTrue();
            (await _sut.TryConsumeAsync("token-1")).Should().BeFalse();
            (await _sut.TryConsumeAsync("unknown")).Should().BeFalse();
        }

        [Fact]
        public async Task TryConsume_ShouldWork_ForStoresWrittenBefore_1_1()
        {
            IRefreshTokenStore store = new LegacyStore(_sut);
            await store.SaveAsync("token-1", ValidEntry());

            (await store.TryConsumeAsync("token-1")).Should().BeTrue();
            (await store.TryConsumeAsync("token-1")).Should().BeFalse();
            (await _sut.GetAsync("token-1"))!.IsRevoked.Should().BeTrue();
        }

        [Fact]
        public async Task Save_ShouldRemove_ExpiredEntries()
        {
            var store = new InMemoryRefreshTokenStore(cleanupInterval: TimeSpan.Zero);
            var expired = ValidEntry() with { ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(-1) };
            await store.SaveAsync("expired-1", expired);
            await store.SaveAsync("expired-2", expired);
            await store.SaveAsync("revoked", ValidEntry());
            await store.RevokeAsync("revoked");

            await store.SaveAsync("valid", ValidEntry());

            store.Count.Should().Be(2);
            (await store.GetAsync("valid")).Should().NotBeNull();
            (await store.GetAsync("revoked"))!.IsRevoked.Should().BeTrue();
        }

        [Fact]
        public async Task Save_ShouldNotScan_BeforeTheCleanupInterval()
        {
            var store = new InMemoryRefreshTokenStore(cleanupInterval: TimeSpan.FromHours(1));
            await store.SaveAsync("expired", ValidEntry() with { ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(-1) });

            await store.SaveAsync("valid", ValidEntry());

            store.Count.Should().Be(2);
        }

        // Implements only the members that existed in 1.0.0.
        private sealed class LegacyStore(InMemoryRefreshTokenStore inner) : IRefreshTokenStore
        {
            public Task SaveAsync(string token, RefreshTokenEntry entry, CancellationToken ct = default)
                => inner.SaveAsync(token, entry, ct);

            public Task<RefreshTokenEntry?> GetAsync(string token, CancellationToken ct = default)
                => inner.GetAsync(token, ct);

            public Task RevokeAsync(string token, CancellationToken ct = default)
                => inner.RevokeAsync(token, ct);

            public Task RevokeAllAsync(string subject, CancellationToken ct = default)
                => inner.RevokeAllAsync(subject, ct);
        }
    }
}
