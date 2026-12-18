using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database.Entities;
using MyGame.Database;
using MyGame.Security.Contracts.Commands;
using MyGame.Security.Contracts.Responses;
using MyGame.Security.Contracts.Services;

namespace MyGame.Security.CommandHandlers;

public class RegisterUserCommandHandler(IMediator mediator, IDbContextFactory<MyGameContext> contextFactory, IPasswordHasher passwordHasher) : ICommandHandler<CreateUserCommand, AuthenticationResult>
{
    public async ValueTask<AuthenticationResult> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var existingUser = await FindUserAsync(context, command.Username, cancellationToken);
        if (existingUser != null)
        {
            return AuthenticationResult.Failed();
        }

        var password = passwordHasher.HashPassword(command.Password);
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Username = command.Username,
            NickName = command.NickName,
            Password = password,
            Language = command.Language
        };
        context.Users.Add(user);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return AuthenticationResult.Failed();
        }

        return await mediator.Send(new LoginCommand { Username = command.Username, Password = command.Password }, cancellationToken);
    }

    private async Task<UserEntity?> FindUserAsync(MyGameContext context, string username, CancellationToken cancellationToken)
    {
        return await context
            .Users
            .AsNoTracking()
            .Where(x => x.Username == username)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
