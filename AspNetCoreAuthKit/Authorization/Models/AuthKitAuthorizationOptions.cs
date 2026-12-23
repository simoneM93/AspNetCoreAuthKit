using AspNetCoreAuthKit.ApiKey.Constants;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace AspNetCoreAuthKit.Authorization.Models
{
    /// <summary>Settings of the built-in policies.</summary>
    public class AuthKitAuthorizationOptions
    {
        /// <summary>Claim type used for roles. Default: <c>role</c>.</summary>
        public string RoleClaimType { get; set; } = "role";

        /// <summary>Role value that identifies an administrator. Default: <c>admin</c>.</summary>
        public string AdminRoleValue { get; set; } = "admin";

        /// <summary>JWT scheme used by <c>ApiKeyOrJwt</c>.</summary>
        public string JwtScheme { get; set; } = JwtBearerDefaults.AuthenticationScheme;

        /// <summary>API Key scheme used by <c>ApiKeyOrJwt</c>.</summary>
        public string ApiKeyScheme { get; set; } = ApiKeyConstants.AuthenticationScheme;
    }
}
