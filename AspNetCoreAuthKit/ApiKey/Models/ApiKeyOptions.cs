namespace AspNetCoreAuthKit.ApiKey.Models
{
    /// <summary>Settings of API Key authentication.</summary>
    public class ApiKeyOptions
    {
        /// <summary>Header that contains the key. Default: <c>X-Api-Key</c>.</summary>
        public string HeaderName { get; set; } = "X-Api-Key";

        /// <summary>Query string parameter that contains the key. Disabled when <c>null</c>, the default.</summary>
        public string? QueryParamName { get; set; } = null;

        /// <summary>Accepted keys. Ignored when <see cref="ValidateKeyAsync"/> is set.</summary>
        public string[] ValidKeys { get; set; } = [];

        /// <summary>Custom validation, for example against a database.</summary>
        public Func<string, Task<bool>>? ValidateKeyAsync { get; set; } = null;

        /// <summary>Whether the key is added to the user as the <c>apikey</c> claim. Set it to <c>false</c> to keep the key out of claims, and of anything that logs them. Default: <c>true</c>.</summary>
        public bool IncludeKeyInClaims { get; set; } = true;
    }
}