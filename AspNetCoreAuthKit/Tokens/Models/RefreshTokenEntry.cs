namespace AspNetCoreAuthKit.Tokens.Models
{
    /// <summary>Stored data of a refresh token.</summary>
    public record RefreshTokenEntry
    {
        /// <summary>User identifier.</summary>
        public required string Subject { get; init; }
        /// <summary>Expiration.</summary>
        public required DateTimeOffset ExpiresAt { get; init; }
        /// <summary>Whether the token was revoked or already used.</summary>
        public bool IsRevoked { get; init; } = false;
        /// <summary>Creation time.</summary>
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

        /// <summary>Custom data, kept when the token is rotated.</summary>
        public Dictionary<string, string> Metadata { get; init; } = [];

        /// <summary>Whether the token is expired.</summary>
        public bool IsExpired => DateTimeOffset.UtcNow >= ExpiresAt;
        /// <summary>Whether the token can be used.</summary>
        public bool IsValid => !IsRevoked && !IsExpired;
    }
}
