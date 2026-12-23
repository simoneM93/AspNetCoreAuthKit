using AspNetCoreAuthKit.ApiKey.Constants;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace AspNetCoreAuthKit.Common
{
    /// <summary>Default names used by the library.</summary>
    public static class AuthKitDefaults
    {
        /// <summary>JWT Bearer scheme.</summary>
        public const string JwtScheme = JwtBearerDefaults.AuthenticationScheme;
        /// <summary>API Key scheme.</summary>
        public const string ApiKeyScheme = ApiKeyConstants.AuthenticationScheme;

        /// <summary>Subject claim.</summary>
        public const string SubjectClaim = "sub";
        /// <summary>Role claim.</summary>
        public const string RoleClaim = "role";
        /// <summary>Token identifier claim.</summary>
        public const string JtiClaim = "jti";

        /// <summary>Default API key header.</summary>
        public const string ApiKeyHeader = "X-Api-Key";

        /// <summary>Same as <c>CommonPolicies.AdminOnly</c>.</summary>
        public const string PolicyAdminOnly = "AuthKit_AdminOnly";
        /// <summary>Same as <c>CommonPolicies.AuthenticatedUser</c>.</summary>
        public const string PolicyAuthenticatedUser = "AuthKit_AuthenticatedUser";
        /// <summary>Same as <c>CommonPolicies.ApiKeyOrJwt</c>.</summary>
        public const string PolicyApiKeyOrJwt = "AuthKit_ApiKeyOrJwt";
    }
}
