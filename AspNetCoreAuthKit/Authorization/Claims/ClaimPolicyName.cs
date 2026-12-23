using System.Diagnostics.CodeAnalysis;

namespace AspNetCoreAuthKit.Authorization.Claims
{
    /// <summary>
    /// Encodes a claim requirement in a policy name: <c>prefix + type + "__" + value,value</c>,
    /// or <c>prefix + type</c> when any value is accepted.
    /// </summary>
    internal static class ClaimPolicyName
    {
        private const string Prefix = "__AuthKit_Claim__";
        private const string Separator = "__";

        internal static string Build(string claimType, string[] allowedValues)
        {
            var name = Prefix + EscapeType(claimType);
            if (allowedValues.Length == 0)
                return name;

            return name + Separator + string.Join(",", allowedValues.OrderBy(v => v).Select(EscapeValue));
        }

        internal static bool TryParse(
            string policyName,
            [NotNullWhen(true)] out string? claimType,
            [NotNullWhen(true)] out string[]? allowedValues)
        {
            claimType = null;
            allowedValues = null;

            if (!policyName.StartsWith(Prefix, StringComparison.Ordinal) || policyName.Length == Prefix.Length)
                return false;

            var parts = policyName[Prefix.Length..].Split(Separator, 2);
            claimType = Unescape(parts[0]);
            allowedValues = parts.Length == 1 ? [] : parts[1].Split(',').Select(Unescape).ToArray();
            return true;
        }

        // Only sequences that would be read as the separator are escaped, so other names are unchanged.
        private static string EscapeType(string claimType)
        {
            var escaped = claimType.Replace("%", "%25").Replace("__", "%5F%5F");
            return escaped.EndsWith('_') ? escaped[..^1] + "%5F" : escaped;
        }

        // Version 1.0 treated commas inside a value as separators. Existing code may rely on it,
        // so the single parts stay accepted and the literal value is added.
        private static string EscapeValue(string value)
        {
            var escaped = value.Replace("%", "%25");
            return escaped.Contains(',') ? $"{escaped},{escaped.Replace(",", "%2C")}" : escaped;
        }

        private static string Unescape(string text)
            => text.Replace("%5F", "_").Replace("%2C", ",").Replace("%25", "%");
    }
}
