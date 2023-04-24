using Autofac;
using Autofac.Extensions.DependencyInjection;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using MyGame.Api.DataAccess;
using MyGame.Api.Extensions;
using MyGame.Api.Hubs;
using MyGame.Api.Options;
using MyGame.Api.Services;
using Quartz;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddResponseCompression();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "Any",
        builder =>
            builder
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(origin => true)
                .AllowCredentials());
});

builder.Services.AddHostedService<GameLogicBackgroundService>();

builder.Services.AddSignalR();

var connectionString = builder.Configuration.GetConnectionString("Database");

builder.Services.AddDbContext<MyGameContext>(options => options.UseNpgsql(connectionString));

var storageOptionsSection = builder.Configuration.GetSection("StorageOptions");
builder.Services.Configure<StorageOptions>(storageOptionsSection);
var storageOptions = storageOptionsSection.Get<StorageOptions>() ?? throw new ArgumentNullException(nameof(StorageOptions));

var appSettingsSection = builder.Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appSettingsSection);
var appSettings = appSettingsSection.Get<AppSettings>() ?? throw new ArgumentNullException(nameof(AppSettings)); ;

var key = Encoding.ASCII.GetBytes(appSettings.JwtSecret);
builder.Services.AddAuthentication(x =>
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
            var accessToken = context.Request.Query["access_token"];
            if (string.IsNullOrEmpty(accessToken)) return Task.CompletedTask;

            if (context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
            {
                // Read the token out of the query string
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});

builder.Services.AddQuartz(x =>
{
    x.UseDefaultThreadPool();
    x.UseInMemoryStore();
    x.UseMicrosoftDependencyInjectionJobFactory();
});

builder.Services.AddQuartzHostedService(x =>
{
    x.WaitForJobsToComplete = true;
});

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
{
    builder.RegisterType<PasswordHasher>().As<IPasswordHasher>();
    builder.RegisterType<SaltProvider>().As<ISaltProvider>();
    builder.RegisterType<AuthenticationService>().As<IAuthenticationService>();
    builder.RegisterType<GameCoordinator>().As<IGameCoordinator>();
    builder.RegisterType<GameRoundCreator>().As<IGameRoundCreator>();
    builder.RegisterType<VotingCoordinator>().As<IVotingCoordinator>().SingleInstance();
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MyGameContext>();
    dbContext.Database.EnsureCreated();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseResponseCompression();

app.UseRouting();
app.UseCors("Any");

app.UseDefaultFiles();

app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(storageOptions.Path),
    RequestPath = new PathString("/package/assets")
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHub<SessionHub>("/hubs/session");
app.MapHub<PackageUploadHub>("/hubs/packageUpload");
app.MapHub<VotingHub>("/hubs/voting");

app.Run();
