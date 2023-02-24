using Autofac;
using Autofac.Extensions.DependencyInjection;
using FluentScheduler;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using MyGame.Api.DataAccess;
using MyGame.Api.Hubs;
using MyGame.Api.Options;
using MyGame.Api.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddFluentValidation();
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

builder.Services.AddSignalR();

var connectionString = builder.Configuration.GetConnectionString("Database");

builder.Services.AddDbContext<MyGameContext>(options => options.UseNpgsql(connectionString));

var storageOptionsSection = builder.Configuration.GetSection("StorageOptions");
builder.Services.Configure<StorageOptions>(storageOptionsSection);
var storageOptions = storageOptionsSection.Get<StorageOptions>();

var appSettingsSection = builder.Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appSettingsSection);

var appSettings = appSettingsSection.Get<AppSettings>();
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

            // If the request is for our hub...
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) &&
                (path.StartsWithSegments("/session")))
            {
                // Read the token out of the query string
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
{
    builder.RegisterType<PasswordHasher>().As<IPasswordHasher>();
    builder.RegisterType<SaltProvider>().As<ISaltProvider>();
    builder.RegisterType<AuthenticationService>().As<IAuthenticationService>();
    builder.RegisterType<PackageImporter>().As<IPackageImporter>();
    builder.RegisterType<GameCoordinator>().As<IGameCoordinator>();
    builder.RegisterType<GameRoundCreator>().As<IGameRoundCreator>();
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MyGameContext>();
    dbContext.Database.EnsureCreated();
    dbContext.Database.Migrate();
}

JobManager.AddJob(async () =>
{
    using (var scope = app.Services.CreateScope())
    {
        try
        {
            var gameCoordinator = scope.ServiceProvider.GetRequiredService<IGameCoordinator>();
            await gameCoordinator.ExecuteGameLogicAsync();
        }
        catch
        {
        }
    }
}, s => s.ToRunEvery(500).Milliseconds());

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

app.MapHub<SessionHub>("/session");

app.Run();
