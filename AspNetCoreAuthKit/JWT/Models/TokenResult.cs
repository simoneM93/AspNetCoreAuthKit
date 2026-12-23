namespace AspNetCoreAuthKit.JWT.Models
{
    /// <summary>Pair of access and refresh tokens.</summary>
    public record TokenResult
    {
        /// <summary>Signed JWT.</summary>
        public required string AccessToken { get; init; }
        /// <summary>Refresh token.</summary>
        public required string RefreshToken { get; init; }
        /// <summary>Expiration of the access token.</summary>
        public required DateTimeOffset ExpiresAt { get; init; }
    }
}
