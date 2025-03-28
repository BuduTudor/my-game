namespace MyGame.Security.Contracts.Responses;

public class AuthenticationResult
{
    public string Token { get; private set; }
    public bool IsSuccessful { get; private set; }

    private AuthenticationResult() : this(string.Empty) { }

    private AuthenticationResult(string token)
    {
        Token = token;
        IsSuccessful = !string.IsNullOrWhiteSpace(token);
    }

    public static AuthenticationResult Failed()
    {
        return new AuthenticationResult();
    }

    public static AuthenticationResult Success(string token)
    {
        return new AuthenticationResult(token);
    }
}
