using System.Security.Claims;

namespace AspNetCoreAuthKit.JWT.Models
{
    /// <summary>Data of the token to create.</summary>
    public record TokenRequest
    {
        /// <summary>User identifier.</summary>
        public required string Subject { get; init; }
        /// <summary>Additional claims.</summary>
        public IEnumerable<Claim> Claims { get; init; } = [];
        /// <summary>Lifetime of this token, instead of the configured one.</summary>
        public TimeSpan? ExpiresIn { get; init; }
    }
}
