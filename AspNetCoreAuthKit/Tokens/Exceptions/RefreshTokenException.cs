namespace AspNetCoreAuthKit.Tokens.Exceptions
{
    /// <summary>Thrown when a refresh is refused: token unknown, expired, revoked or not matching the access token.</summary>
    /// <param name="message">Reason of the refusal.</param>
    public class RefreshTokenException(string message) : Exception(message) { }
}
