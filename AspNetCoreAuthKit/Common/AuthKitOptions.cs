using AspNetCoreAuthKit.ApiKey.Models;
using AspNetCoreAuthKit.Authorization.Models;
using AspNetCoreAuthKit.JWT.Models;

namespace AspNetCoreAuthKit.Common
{
    /// <summary>Selects the modules enabled by <c>AddAuthKit</c>.</summary>
    public class AuthKitOptions
    {
        internal JwtAuthOptions? JwtOptions { get; private set; }
        internal ApiKeyOptions? ApiKeyOptions { get; private set; }
        internal AuthKitAuthorizationOptions? AuthorizationOptions { get; private set; }
        internal RefreshTokenStoreOptions? RefreshTokenOptions { get; private set; }

        /// <summary>Enables JWT Bearer authentication.</summary>
        public AuthKitOptions UseJwt(Action<JwtAuthOptions> configure)
        {
            JwtOptions = new JwtAuthOptions();
            configure(JwtOptions);
            return this;
        }

        /// <summary>Enables API Key authentication.</summary>
        public AuthKitOptions UseApiKey(Action<ApiKeyOptions> configure)
        {
            ApiKeyOptions = new ApiKeyOptions();
            configure(ApiKeyOptions);
            return this;
        }

        /// <summary>Customizes the built-in policies.</summary>
        public AuthKitOptions UseAuthorization(Action<AuthKitAuthorizationOptions>? configure = null)
        {
            AuthorizationOptions = new AuthKitAuthorizationOptions();
            configure?.Invoke(AuthorizationOptions);
            return this;
        }

        /// <summary>Enables refresh tokens. Requires <see cref="UseJwt"/>.</summary>
        public AuthKitOptions UseRefreshTokens(Action<RefreshTokenStoreOptions>? configure = null)
        {
            RefreshTokenOptions = new RefreshTokenStoreOptions();
            configure?.Invoke(RefreshTokenOptions);
            return this;
        }
    }
}
