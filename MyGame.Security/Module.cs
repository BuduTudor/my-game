using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MyGame.Infrastructure;
using MyGame.Security.Contracts.Commands;
using MyGame.Security.Contracts.Configuration;
using MyGame.Security.Contracts.Services;
using MyGame.Security.Requirements;
using MyGame.Security.Services;
using MyGame.Security.Validation;
using System.Text;
using MyGame.Security.Contracts.Models;

namespace MyGame.Security;

public class Module : DependencyModule
{
    public override void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var securityOptionsSection = configuration.GetSection("SecurityOptions");
        services.Configure<SecurityOptions>(securityOptionsSection);
        var securityOptions = securityOptionsSection.Get<SecurityOptions>() ?? new SecurityOptions();

        var key = Encoding.ASCII.GetBytes(securityOptions.JwtSecret);
        services.AddAuthentication(x =>
        {
            x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(x =>
        {
            x.RequireHttpsMetadata = false;
            x.SaveToken = true;
            x.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            };
            x.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    if (string.IsNullOrEmpty(context.Token) &&
                        !context.Request.Headers.Authorization.ToString().StartsWith("Bearer "))
                    {
                        if (!string.IsNullOrEmpty(context.Request.Cookies[AuthCookie.Name]))
                        {
                            context.Token = context.Request.Cookies[AuthCookie.Name];
                        }
                    }
                    return Task.CompletedTask;
                }
            };
        });

        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.AdministratorPrivileges, policy => policy.AddRequirements(new RequireAllPermissionRequirement(Permissions.Admin)));

        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        services.AddTransient<IValidator<CreateUserCommand>, CreateUserCommandValidator>();
        services.AddTransient<IValidator<LoginCommand>, LoginCommandValidator>();
        services.AddSingleton<IUserContext, UserContextProvider>();
        services.AddSingleton<IAuthorizationHandler, RequireAllPermissionRequirementHandler>();
    }
}
