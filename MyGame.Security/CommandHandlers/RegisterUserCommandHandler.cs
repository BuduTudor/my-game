using Mediator;
using MyGame.Database.Entities;
using MyGame.Database;
using MyGame.Security.Contracts.Commands;
using MyGame.Security.Contracts.Responses;
using Microsoft.EntityFrameworkCore;
using MyGame.Security.Contracts.Services;

namespace MyGame.Security.CommandHandlers;

public class RegisterUserCommandHandler(IMediator mediator, MyGameContext myGameContext, IPasswordHasher passwordHasher) : ICommandHandler<CreateUserCommand, AuthenticationResult>
{
    public async ValueTask<AuthenticationResult> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var existingUser = await FindUserAsync(command.Username, cancellationToken).ConfigureAwait(false);
        if (existingUser != null)
        {
            return AuthenticationResult.Failed();
        }

        var password = passwordHasher.HashPassword(command.Password);
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Username = command.Username,
            Password = password,
            Language = command.Language
        };
        myGameContext.Users.Add(user);
        await myGameContext.SaveChangesAsync(cancellationToken);

        return await mediator.Send(new LoginCommand { Username = command.Username, Password = command.Password }, cancellationToken);
    }

    private async Task<UserEntity?> FindUserAsync(string username, CancellationToken cancellationToken)
    {
        return await myGameContext
            .Users
            .AsNoTracking()
            .Where(x => x.Username == username)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
