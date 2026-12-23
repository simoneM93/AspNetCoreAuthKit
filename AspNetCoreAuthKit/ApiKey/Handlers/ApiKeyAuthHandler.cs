using AspNetCoreAuthKit.ApiKey.Constants;
using AspNetCoreAuthKit.ApiKey.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Encodings.Web;

namespace AspNetCoreAuthKit.ApiKey.Handlers
{
    /// <summary>Authenticates requests by the API key in a header or, if enabled, in the query string.</summary>
    public class ApiKeyAuthHandler : AuthenticationHandler<ApiKeyAuthSchemeOptions>
    {
        private readonly ApiKeyOptions _apiKeyOptions;

        /// <summary>Creates the handler.</summary>
        public ApiKeyAuthHandler(
            IOptionsMonitor<ApiKeyAuthSchemeOptions> schemeOptions,
            IOptions<ApiKeyOptions> apiKeyOptions,
            ILoggerFactory logger,
            UrlEncoder encoder)
            : base(schemeOptions, logger, encoder)
        {
            _apiKeyOptions = apiKeyOptions.Value;
        }

        /// <inheritdoc />
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            string? apiKey = ExtractApiKey();

            if (string.IsNullOrWhiteSpace(apiKey))
                return AuthenticateResult.NoResult();

            bool isValid = await IsValidKeyAsync(apiKey);

            if (!isValid)
                return AuthenticateResult.Fail("API Key non valida.");

            var claims = new List<Claim>
            {
                new(ClaimTypes.AuthenticationMethod, ApiKeyConstants.AuthenticationScheme)
            };

            if (_apiKeyOptions.IncludeKeyInClaims)
                claims.Insert(0, new Claim(ApiKeyConstants.ClaimType, apiKey));

            var identity = new ClaimsIdentity(claims, ApiKeyConstants.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, ApiKeyConstants.AuthenticationScheme);

            return AuthenticateResult.Success(ticket);
        }

        private string? ExtractApiKey()
        {
            if (Request.Headers.TryGetValue(_apiKeyOptions.HeaderName, out var headerValue))
                return headerValue.ToString();

            if (_apiKeyOptions.QueryParamName is not null &&
                Request.Query.TryGetValue(_apiKeyOptions.QueryParamName, out var queryValue))
                return queryValue.ToString();

            return null;
        }

        private async Task<bool> IsValidKeyAsync(string apiKey)
        {
            if (_apiKeyOptions.ValidateKeyAsync is not null)
                return await _apiKeyOptions.ValidateKeyAsync(apiKey);

            return IsInValidKeys(apiKey);
        }

        // Compares every key in constant time, so response times do not reveal how much of a key is correct.
        private bool IsInValidKeys(string apiKey)
        {
            var candidate = MemoryMarshal.AsBytes(apiKey.AsSpan());
            var found = false;

            foreach (var validKey in _apiKeyOptions.ValidKeys ?? [])
                found |= CryptographicOperations.FixedTimeEquals(candidate, MemoryMarshal.AsBytes(validKey.AsSpan()));

            return found;
        }
    }

    /// <summary>Scheme options. The API key settings are in <see cref="ApiKeyOptions"/>.</summary>
    public class ApiKeyAuthSchemeOptions : AuthenticationSchemeOptions { }
}
