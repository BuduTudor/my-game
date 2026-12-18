using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MyGame.Database;
using MyGame.Database.Entities;
using MyGame.Security.Contracts.Commands;
using MyGame.Security.Contracts.Configuration;
using MyGame.Security.Contracts.Responses;
using MyGame.Security.Contracts.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MyGame.Security.CommandHandlers;

public class LoginCommandHandler(IDbContextFactory<MyGameContext> contextFactory, IOptions<SecurityOptions> securityOptions, IPasswordHasher passwordHasher) : ICommandHandler<LoginCommand, AuthenticationResult>
{
    private const string DummyPasswordHash = "AAAAAQAATiAAAAAQAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA";

    public async ValueTask<AuthenticationResult> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var user = await FindUserAsync(command.Username, cancellationToken);
        if (user == null)
        {
            passwordHasher.ArePasswordsEqual(DummyPasswordHash, command.Password);
            return AuthenticationResult.Failed();
        }

        var isPasswordValid = passwordHasher.ArePasswordsEqual(user.Password, command.Password);

        if (!isPasswordValid)
        {
            return AuthenticationResult.Failed();
        }

        var token = GenerateAuthenticationToken(user);

        return AuthenticationResult.Success(token);
    }

    private async Task<UserEntity?> FindUserAsync(string username, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        
        return await context
            .Users
            .Include(x => x.Claims)
            .AsNoTracking()
            .Where(x => x.Username == username)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private string GenerateAuthenticationToken(UserEntity user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(securityOptions.Value.JwtSecret);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                ..user.Claims.Select(x => new Claim("permission", x.Value)),
            ]),
            Expires = DateTime.UtcNow.AddMinutes(securityOptions.Value.JwtExpiry),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
