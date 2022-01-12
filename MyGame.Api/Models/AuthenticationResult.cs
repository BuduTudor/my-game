namespace MyGame.Api.Models
{
    public class AuthenticationResult
    {
        public string Token { get; private set; }
        public bool IsSuccessful { get; private set; }

        private AuthenticationResult() : this(null) { }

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
}
