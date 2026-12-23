namespace AspNetCoreAuthKit.JWT.Models
{
    /// <summary>Settings of refresh token storage.</summary>
    public class RefreshTokenStoreOptions
    {
        /// <summary>Type that implements <c>IRefreshTokenStore</c>, registered as a singleton. In memory when <c>null</c>.</summary>
        public Type? CustomStore { get; set; } = null;
    }
}
