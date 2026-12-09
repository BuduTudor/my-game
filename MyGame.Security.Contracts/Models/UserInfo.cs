namespace MyGame.Security.Contracts.Models;

public class UserInfo
{
    public string Username { get; set; } = string.Empty;
    public string? NickName { get; set; }
    public string? Avatar { get; set; }
}