using Microsoft.Extensions.Options;
using MyGame.Api.DataAccess;
using MyGame.Api.Options;
using MyGame.Api.Models;
using MyGame.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using MyGame.Api.Commands;

namespace MyGame.Api.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly MyGameContext _myGameContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AppSettings _appSettings;

    public AuthenticationService(MyGameContext playgroundContext, IPasswordHasher passwordHasher, IOptions<AppSettings> appSettings)
    {
        _myGameContext = playgroundContext;
        _passwordHasher = passwordHasher;
        _appSettings = appSettings.Value;
    }

    public async Task<AuthenticationResult> AuthenticateAsync(UserCredentials credentials, CancellationToken cancellationToken)
    {
        var user = await FindUserAsync(credentials.Username, cancellationToken).ConfigureAwait(false);
        if (user == null)
        {
            return AuthenticationResult.Failed();
        }

        var isPasswordValid = _passwordHasher.ArePasswordsEqual(user.Password, credentials.Password);

        if (!isPasswordValid)
        {
            return AuthenticationResult.Failed();
        }

        var token = GenerateAuthenticationToken(user);

        return AuthenticationResult.Success(token);
    }

    public async Task<AuthenticationResult> RegisterAsync(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var existingUser = await FindUserAsync(command.Username, cancellationToken).ConfigureAwait(false);
        if (existingUser != null)
        {
            return AuthenticationResult.Failed();
        }

        var password = _passwordHasher.HashPassword(command.Password);
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Username = command.Username,
            Password = password,
            Language = command.Language
        };
        _myGameContext.Users.Add(user);
        await _myGameContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return await AuthenticateAsync(new UserCredentials
        {
            Username = command.Username,
            Password = command.Password
        }, cancellationToken).ConfigureAwait(false);
    }

    private async Task<UserEntity?> FindUserAsync(string username, CancellationToken cancellationToken)
    {
        return await _myGameContext
            .Users
            .AsNoTracking()
            .Where(x => x.Username == username)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    private string GenerateAuthenticationToken(UserEntity user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_appSettings.JwtSecret);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, user.Username.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            }),
            Expires = DateTime.UtcNow.AddMinutes(_appSettings.JwtExpiry),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
